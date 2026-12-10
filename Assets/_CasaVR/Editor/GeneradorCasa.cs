using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// Arma toda la casa con figuras basicas (cubos, cilindros, esferas).
// Menu: Casa VR > Generar casa
// No es perfecto a proposito: los muebles quedan un poquito chuecos y con
// colores que varian, como si los hubiera acomodado alguien a mano.
public static class GeneradorCasa
{
    const string CARPETA = "Assets/_CasaVR";
    const string RUTA_ESCENA = CARPETA + "/Escenas/Casa.unity";
    const float ALTO_PARED = 2.8f;
    const float GROSOR = 0.15f;

    static System.Random rnd;
    static Dictionary<string, Material> mats;

    // ---------- materiales ----------
    static Material mPared, mParedExt, mMadera, mMaderaClara, mMaderaOscura, mPiso, mAzulejo, mConcreto,
        mBlanco, mNegro, mVidrio, mMetal, mTela, mTelaRoja, mPasto, mTierra, mHojas, mTronco,
        mCoche, mLlanta, mLuzBlanca, mLuzRoja, mCeramica, mGranito, mTecho, mAlfombra, mAlfombra2,
        mCobija, mEspejo, mPlato, mFoco;

    [MenuItem("Casa VR/Generar casa")]
    public static void Generar()
    {
        rnd = new System.Random(1234); // misma semilla = misma casa cada vez
        mats = new Dictionary<string, Material>();

        var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        CrearMateriales();

        var casa = new GameObject("Casa").transform;

        ConstruirEstructura(casa);
        ConstruirSala(Grupo("Sala", casa));
        ConstruirCocina(Grupo("Cocina", casa));
        ConstruirComedor(Grupo("Comedor", casa));
        ConstruirBano(Grupo("Bano", casa));
        ConstruirRecamara(Grupo("Recamara", casa));
        ConstruirGaraje(Grupo("Garaje", casa));
        ConstruirExterior(new GameObject("Exterior").transform);
        ConfigurarIluminacion();
        CrearJugador();

        EditorSceneManager.SaveScene(escena, RUTA_ESCENA);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(RUTA_ESCENA, true) };
        PlayerSettings.productName = "Casa VR";
        AssetDatabase.SaveAssets();
        Debug.Log("Casa generada en " + RUTA_ESCENA);
    }

    // para correrlo desde la terminal con -executeMethod
    public static void GenerarDesdeBatch()
    {
        Generar();
    }

    // =====================================================================
    //  ESTRUCTURA: pisos, paredes, techo, puertas
    // =====================================================================
    static void ConstruirEstructura(Transform casa)
    {
        var est = Grupo("Estructura", casa);

        // pisos (arriba del piso queda en y = 0)
        Caja("Piso_Sala", est, new Vector3(4, -0.05f, 3), new Vector3(8, 0.1f, 6), mPiso, 0);
        Caja("Piso_Cocina", est, new Vector3(12, -0.05f, 3), new Vector3(8, 0.1f, 6), mAzulejo, 0);
        Caja("Piso_Recamara", est, new Vector3(4, -0.05f, 9), new Vector3(8, 0.1f, 6), mPiso, 0);
        Caja("Piso_Bano", est, new Vector3(10, -0.05f, 9), new Vector3(4, 0.1f, 6), mAzulejo, 0);
        Caja("Piso_Comedor", est, new Vector3(14, -0.05f, 9), new Vector3(4, 0.1f, 6), mPiso, 0);
        Caja("Piso_Garaje", est, new Vector3(19, -0.05f, 4), new Vector3(6, 0.1f, 8), mConcreto, 0);

        // paredes exteriores
        Pared(est, "Pared_Frente", new Vector3(0, 0, 0), new Vector3(16, 0, 0), mParedExt,
            Ventana(2.5f), Hueco(6.5f, 1.0f), Ventana(11.5f, 1.4f, 1.15f, 0.8f));
        Pared(est, "Pared_Atras", new Vector3(0, 0, 12), new Vector3(16, 0, 12), mParedExt,
            Ventana(1.5f), Ventana(14f));
        Pared(est, "Pared_Izq", new Vector3(0, 0, 0), new Vector3(0, 0, 12), mParedExt,
            Ventana(1.2f), Ventana(10.8f));
        Pared(est, "Pared_Der", new Vector3(16, 0, 0), new Vector3(16, 0, 12), mParedExt,
            Hueco(3f, 1.0f), Ventana(9f));

        // paredes interiores
        Pared(est, "Pared_SalaRecamara", new Vector3(0, 0, 6), new Vector3(16, 0, 6), mPared,
            Hueco(1.5f, 1.0f), Hueco(14f, 1.6f));
        Pared(est, "Pared_SalaCocina", new Vector3(8, 0, 0), new Vector3(8, 0, 6), mPared, Hueco(3f, 2.0f, 2.3f));
        Pared(est, "Pared_RecamaraBano", new Vector3(8, 0, 6), new Vector3(8, 0, 12), mPared);
        Pared(est, "Pared_BanoComedor", new Vector3(12, 0, 6), new Vector3(12, 0, 12), mPared, Hueco(9f, 0.9f));

        // garaje
        Pared(est, "Garaje_Frente", new Vector3(16, 0, 0), new Vector3(22, 0, 0), mParedExt, Hueco(3f, 3.4f, 2.4f));
        Pared(est, "Garaje_Atras", new Vector3(16, 0, 8), new Vector3(22, 0, 8), mParedExt);
        Pared(est, "Garaje_Der", new Vector3(22, 0, 0), new Vector3(22, 0, 8), mParedExt, Ventana(5f, 1.0f, 1.3f, 0.7f));

        // plafon (techo de adentro)
        Caja("Plafon_Casa", est, new Vector3(8, ALTO_PARED + 0.05f, 6), new Vector3(16.2f, 0.1f, 12.2f), mBlanco, 0);
        Caja("Plafon_Garaje", est, new Vector3(19, ALTO_PARED + 0.05f, 4), new Vector3(6.2f, 0.1f, 8.2f), mBlanco, 0);

        // techo de dos aguas
        float subida = 1.6f;
        float ang = Mathf.Atan2(subida, 6f) * Mathf.Rad2Deg;
        float largo = Mathf.Sqrt(36f + subida * subida) + 0.5f;
        var t1 = Caja("Techo_A", est, new Vector3(8, ALTO_PARED + 0.1f + subida / 2, 2.9f), new Vector3(17f, 0.12f, largo), mTecho, 0);
        t1.transform.localRotation = Quaternion.Euler(-ang, 0, 0);
        var t2 = Caja("Techo_B", est, new Vector3(8, ALTO_PARED + 0.1f + subida / 2, 9.1f), new Vector3(17f, 0.12f, largo), mTecho, 0);
        t2.transform.localRotation = Quaternion.Euler(ang, 0, 0);
        // tapas triangulares de los lados (escalonadas, quedaron medio "pixeleadas" pero se ven bien)
        for (int lado = 0; lado < 2; lado++)
        {
            float x = lado == 0 ? 0f : 16f;
            for (int i = 0; i < 6; i++)
            {
                float ancho = 12f * (1f - i / 6f);
                Caja("Tapa_" + lado + "_" + i, est, new Vector3(x, ALTO_PARED + 0.1f + subida * i / 6f + subida / 12f, 6),
                    new Vector3(GROSOR, subida / 6f, ancho), mParedExt, 0);
            }
        }
        Caja("Techo_Garaje", est, new Vector3(19, ALTO_PARED + 0.16f, 4), new Vector3(6.5f, 0.12f, 8.5f), mTecho, 0);

        // puertas que se abren
        PuertaGiratoria(est, "Puerta_Principal", new Vector3(6.0f, 0, 0), 0, 1.0f, mMaderaOscura).anguloAbierta = -95; // que abra hacia adentro
        PuertaGiratoria(est, "Puerta_Recamara", new Vector3(1.0f, 0, 6), 0, 1.0f, mMaderaClara);
        PuertaGiratoria(est, "Puerta_Bano", new Vector3(12, 0, 8.55f), -90, 0.9f, mMaderaClara);
        PuertaGiratoria(est, "Puerta_Garaje", new Vector3(16, 0, 2.5f), -90, 1.0f, mMaderaClara);

        // porton del garaje
        var porton = Caja("Porton_Garaje", est, new Vector3(19, 1.2f, 0.1f), new Vector3(3.35f, 2.4f, 0.08f), mMetal, 0);
        porton.AddComponent<PortonGaraje>();
        for (int i = 1; i < 6; i++)
            Caja("Linea_Porton", porton.transform, new Vector3(0, -0.5f + i / 6f, -0.6f), new Vector3(1f, 0.01f, 0.5f), mNegro, 0);

        // apagadores / focos de techo por cuarto
        FocoTecho(est, "Foco_Sala", new Vector3(4, 0, 3));
        FocoTecho(est, "Foco_Cocina", new Vector3(12, 0, 3));
        FocoTecho(est, "Foco_Recamara", new Vector3(4, 0, 9));
        FocoTecho(est, "Foco_Bano", new Vector3(10, 0, 9));
        FocoTecho(est, "Foco_Comedor", new Vector3(14, 0, 9));
        FocoTecho(est, "Foco_Garaje", new Vector3(19, 0, 5));
    }

    // =====================================================================
    //  SALA
    // =====================================================================
    static void ConstruirSala(Transform s)
    {
        Caja("Alfombra", s, new Vector3(3, 0.005f, 3), new Vector3(3.2f, 0.01f, 2.4f), mAlfombra, 0.5f);

        // tele y mueble
        Caja("Mueble_TV", s, new Vector3(0.35f, 0.25f, 3), new Vector3(0.5f, 0.5f, 1.9f), mMaderaOscura);
        var tele = Grupo("Television", s, new Vector3(0.38f, 0.5f, 3));
        Caja("Base_TV", tele, new Vector3(0, 0.02f, 0), new Vector3(0.2f, 0.04f, 0.35f), mNegro, 0);
        Caja("Cuello_TV", tele, new Vector3(0, 0.12f, 0), new Vector3(0.04f, 0.2f, 0.06f), mNegro, 0);
        Caja("Marco_TV", tele, new Vector3(0, 0.55f, 0), new Vector3(0.06f, 0.72f, 1.25f), mNegro, 0);
        var pantalla = Caja("Pantalla", tele, new Vector3(0.035f, 0.55f, 0), new Vector3(0.01f, 0.66f, 1.18f), NuevoMat("Pantalla", new Color(0.05f, 0.05f, 0.05f), 0.9f), 0);
        var tv = tele.gameObject.AddComponent<Television>();
        tv.pantalla = pantalla.GetComponent<Renderer>();
        var brillo = new GameObject("BrilloTV").AddComponent<Light>();
        brillo.transform.SetParent(tele, false);
        brillo.transform.localPosition = new Vector3(0.6f, 0.55f, 0);
        brillo.type = LightType.Point; brillo.range = 4; brillo.intensity = 0.8f;
        tv.brillo = brillo;
        // consola de videojuegos bajo la tele
        Caja("Consola", s, new Vector3(0.4f, 0.53f, 3.75f), new Vector3(0.28f, 0.06f, 0.3f), mBlanco);

        // sillon de 3
        var sofa = Grupo("Sillon", s, new Vector3(4.3f, 0, 3));
        Caja("Asiento", sofa, new Vector3(0, 0.22f, 0), new Vector3(0.9f, 0.44f, 2.2f), mTela);
        Caja("Respaldo", sofa, new Vector3(0.38f, 0.62f, 0), new Vector3(0.2f, 0.8f, 2.2f), mTela);
        Caja("Brazo_A", sofa, new Vector3(0, 0.33f, 1.15f), new Vector3(0.9f, 0.62f, 0.16f), mTela);
        Caja("Brazo_B", sofa, new Vector3(0, 0.33f, -1.15f), new Vector3(0.9f, 0.62f, 0.16f), mTela);
        for (int i = 0; i < 3; i++)
            Caja("Cojin_" + i, sofa, new Vector3(-0.05f, 0.5f, -0.7f + i * 0.7f), new Vector3(0.72f, 0.12f, 0.66f), mTela, 2.5f);
        Agarrar(Caja("Cojin_Decorativo", sofa, new Vector3(0.2f, 0.75f, 0.75f), new Vector3(0.14f, 0.38f, 0.38f), mTelaRoja, 0), "cojin", 0.3f);

        // sillon individual
        var sillon = Grupo("Sillon_Individual", s, new Vector3(2.9f, 0, 5.2f), 25);
        Caja("Asiento", sillon, new Vector3(0, 0.22f, 0), new Vector3(0.8f, 0.44f, 0.8f), mTelaRoja);
        Caja("Respaldo", sillon, new Vector3(0, 0.62f, 0.33f), new Vector3(0.8f, 0.8f, 0.16f), mTelaRoja);
        Caja("Brazo_A", sillon, new Vector3(0.38f, 0.33f, 0), new Vector3(0.12f, 0.62f, 0.8f), mTelaRoja);
        Caja("Brazo_B", sillon, new Vector3(-0.38f, 0.33f, 0), new Vector3(0.12f, 0.62f, 0.8f), mTelaRoja);

        // mesa de centro con cosas encima
        float yMesa = Mesa(s, "Mesa_Centro", new Vector3(2.6f, 0, 3), 0.6f, 1.1f, 0.42f, mMaderaClara);
        Agarrar(Caja("Control_Remoto", s, new Vector3(2.7f, yMesa + 0.013f, 3.2f), new Vector3(0.05f, 0.02f, 0.17f), mNegro, 2f), "control de la tele", 0.15f);
        Agarrar(Taza(s, new Vector3(2.5f, yMesa, 2.75f), new Color(0.85f, 0.3f, 0.25f)), "taza", 0.25f);
        Agarrar(Vaso(s, new Vector3(2.7f, yMesa, 2.65f)), "vaso", 0.2f);
        Caja("Revista", s, new Vector3(2.55f, yMesa + 0.006f, 3.4f), new Vector3(0.22f, 0.01f, 0.3f), NuevoMat("Revista", new Color(0.9f, 0.75f, 0.2f)), 4f);

        // lampara de pie
        var lamp = Grupo("Lampara_Pie", s, new Vector3(5.2f, 0, 5.4f));
        Cilindro("Base", lamp, new Vector3(0, 0.02f, 0), 0.3f, 0.04f, mMetal, 0);
        Cilindro("Tubo", lamp, new Vector3(0, 0.8f, 0), 0.03f, 1.55f, mMetal, 0.5f);
        var pantallaLamp = Cilindro("Pantalla", lamp, new Vector3(0, 1.6f, 0), 0.4f, 0.3f, mFoco, 0);
        AgregarLuz(lamp, new Vector3(0, 1.5f, 0), 5f, 0.9f, pantallaLamp);

        // librero con libros
        Librero(s, new Vector3(7.72f, 0, 5f), -90);

        // plantita
        Planta(s, new Vector3(0.45f, 0, 5.5f), 1.0f);
        Planta(s, new Vector3(7.5f, 0, 0.45f), 0.7f);

        // cuadros
        Cuadro(s, new Vector3(4.92f, 1.6f, 0.09f), 0, new Vector2(1.0f, 0.7f), new Color(0.3f, 0.5f, 0.7f));
        Cuadro(s, new Vector3(0.09f, 1.75f, 4.6f), 90, new Vector2(0.4f, 0.5f), new Color(0.8f, 0.6f, 0.3f));

        // tapete de la entrada
        Caja("Tapete_Entrada", s, new Vector3(6.5f, 0.006f, 0.6f), new Vector3(0.9f, 0.012f, 0.55f), mTierra, 3f);
    }

    // =====================================================================
    //  COCINA
    // =====================================================================
    static void ConstruirCocina(Transform c)
    {
        // gabinetes de abajo + cubierta
        Caja("Gabinetes", c, new Vector3(11.5f, 0.45f, 0.38f), new Vector3(5f, 0.9f, 0.6f), mMaderaClara, 0);
        Caja("Cubierta", c, new Vector3(11.5f, 0.92f, 0.38f), new Vector3(5.05f, 0.04f, 0.66f), mGranito, 0);
        for (int i = 0; i < 6; i++)
        {
            float x = 9.25f + i * 0.84f;
            Caja("Jaladera_" + i, c, new Vector3(x, 0.75f, 0.69f), new Vector3(0.14f, 0.02f, 0.02f), mMetal, 1.5f);
            Caja("Linea_" + i, c, new Vector3(x + 0.41f, 0.45f, 0.685f), new Vector3(0.01f, 0.86f, 0.01f), mMaderaOscura, 0);
        }

        // tarja (fregadero) con llave
        Caja("Tarja", c, new Vector3(10, 0.945f, 0.4f), new Vector3(0.6f, 0.01f, 0.42f), mMetal, 0);
        Cilindro("Llave_Tubo", c, new Vector3(10, 1.07f, 0.17f), 0.03f, 0.25f, mMetal, 0);
        Caja("Llave_Salida", c, new Vector3(10, 1.18f, 0.25f), new Vector3(0.03f, 0.03f, 0.18f), mMetal, 0);
        Agarrar(Caja("Esponja", c, new Vector3(10.4f, 0.965f, 0.2f), new Vector3(0.1f, 0.04f, 0.07f), NuevoMat("Esponja", new Color(0.95f, 0.85f, 0.2f)), 3f), "esponja", 0.05f);

        // estufa en la cubierta
        Caja("Parrilla", c, new Vector3(12.8f, 0.945f, 0.4f), new Vector3(0.75f, 0.01f, 0.55f), mNegro, 0);
        for (int i = 0; i < 4; i++)
        {
            float dx = (i % 2 == 0 ? -0.18f : 0.18f);
            float dz = (i < 2 ? -0.13f : 0.13f);
            Cilindro("Quemador_" + i, c, new Vector3(12.8f + dx, 0.955f, 0.4f + dz), 0.14f, 0.02f, mMetal, 0);
        }
        var olla = Cilindro("Olla", c, new Vector3(12.62f, 0.965f + 0.09f, 0.27f), 0.24f, 0.18f, mMetal, 0);
        Agarrar(olla, "olla", 1.2f);
        Caja("Campana", c, new Vector3(12.8f, 2.05f, 0.33f), new Vector3(0.8f, 0.3f, 0.5f), mMetal, 0);

        // alacenas de arriba (dejamos espacio para la ventana)
        Caja("Alacena_A", c, new Vector3(9.6f, 2.05f, 0.25f), new Vector3(1.2f, 0.7f, 0.35f), mMaderaClara);
        Caja("Alacena_B", c, new Vector3(13.85f, 2.05f, 0.25f), new Vector3(0.6f, 0.7f, 0.35f), mMaderaClara);

        // refri
        var refri = Grupo("Refrigerador", c, new Vector3(15.5f, 0, 0.5f));
        Caja("Cuerpo", refri, new Vector3(0, 0.95f, 0), new Vector3(0.8f, 1.9f, 0.75f), mBlanco, 0.4f);
        Caja("Division", refri, new Vector3(0, 1.3f, 0.378f), new Vector3(0.78f, 0.01f, 0.01f), mNegro, 0);
        Caja("Manija_Arriba", refri, new Vector3(-0.3f, 1.6f, 0.4f), new Vector3(0.03f, 0.35f, 0.04f), mMetal, 0);
        Caja("Manija_Abajo", refri, new Vector3(-0.3f, 0.95f, 0.4f), new Vector3(0.03f, 0.4f, 0.04f), mMetal, 0);
        // imanes en el refri, cada quien tiene los suyos
        for (int i = 0; i < 4; i++)
            Caja("Iman_" + i, refri, new Vector3(-0.1f + i * 0.09f, 1.5f + Ruido(0.15f), 0.38f), new Vector3(0.05f, 0.05f, 0.01f),
                NuevoMat("Iman_" + i, Color.HSVToRGB(Rand01(), 0.7f, 0.9f)), 6f);

        // mesita de la cocina
        float y = Mesa(c, "Mesa_Cocina", new Vector3(11.5f, 0, 3.6f), 1.6f, 0.9f, 0.76f, mMadera);
        Silla(c, new Vector3(11.1f, 0, 3.0f), 0, mMadera);
        Silla(c, new Vector3(11.9f, 0, 3.0f), 0, mMadera);
        Silla(c, new Vector3(11.1f, 0, 4.2f), 180, mMadera);
        Silla(c, new Vector3(11.9f, 0, 4.2f), 180, mMadera);

        // cosas encima de la mesa: vasos, platos, frutero
        Agarrar(Vaso(c, new Vector3(11.0f, y, 3.4f)), "vaso", 0.2f);
        Agarrar(Vaso(c, new Vector3(12.05f, y, 3.85f)), "vaso", 0.2f);
        Agarrar(Vaso(c, new Vector3(11.2f, y, 3.85f)), "vaso", 0.2f);
        Agarrar(Plato(c, new Vector3(11.0f, y, 3.75f)), "plato", 0.3f);
        Agarrar(Plato(c, new Vector3(12.0f, y, 3.45f)), "plato", 0.3f);
        Frutero(c, new Vector3(11.55f, y, 3.6f));
        Agarrar(Botella(c, new Vector3(11.7f, y, 3.25f), new Color(0.2f, 0.55f, 0.25f, 0.6f)), "botella", 0.5f);

        // cosas en la cubierta
        Agarrar(Taza(c, new Vector3(9.4f, 0.94f, 0.45f), new Color(0.2f, 0.4f, 0.8f)), "taza", 0.25f);
        Agarrar(Taza(c, new Vector3(9.25f, 0.94f, 0.3f), Color.white), "taza", 0.25f);
        Agarrar(Plato(c, new Vector3(11.3f, 0.94f, 0.4f)), "plato", 0.3f);
        Agarrar(Plato(c, new Vector3(11.3f, 0.96f, 0.4f)), "plato", 0.3f);
        Agarrar(Plato(c, new Vector3(11.3f, 0.98f, 0.4f)), "plato", 0.3f);
        Agarrar(Caja("Tabla_Picar", c, new Vector3(11.85f, 0.95f, 0.45f), new Vector3(0.35f, 0.02f, 0.25f), mMaderaClara, 4f), "tabla de picar", 0.4f);
        Agarrar(Botella(c, new Vector3(13.35f, 0.94f, 0.3f), new Color(0.6f, 0.3f, 0.1f, 0.7f)), "botella de aceite", 0.5f);
        Caja("Microondas", c, new Vector3(13.75f, 1.093f, 0.38f), new Vector3(0.5f, 0.3f, 0.38f), mNegro, 1.5f);
        Cilindro("Bote_Basura", c, new Vector3(15.6f, 0.3f, 1.3f), 0.35f, 0.6f, mMetal);
    }

    // =====================================================================
    //  COMEDOR
    // =====================================================================
    static void ConstruirComedor(Transform c)
    {
        float y = Mesa(c, "Mesa_Comedor", new Vector3(14, 0, 9.2f), 1.0f, 1.9f, 0.76f, mMaderaOscura);
        Silla(c, new Vector3(13.25f, 0, 8.6f), 90, mMaderaOscura);
        Silla(c, new Vector3(13.25f, 0, 9.8f), 90, mMaderaOscura);
        Silla(c, new Vector3(14.75f, 0, 8.6f), -90, mMaderaOscura);
        Silla(c, new Vector3(14.75f, 0, 9.8f), -90, mMaderaOscura);
        Silla(c, new Vector3(14f, 0, 10.5f), 180, mMaderaOscura);

        Caja("Mantel", c, new Vector3(14, y + 0.003f, 9.2f), new Vector3(0.25f, 0.006f, 1.9f), mTelaRoja, 0.5f);

        // puesto para 4 personas
        Vector3[] lugares = {
            new Vector3(13.72f, y, 8.6f), new Vector3(13.72f, y, 9.8f),
            new Vector3(14.28f, y, 8.6f), new Vector3(14.28f, y, 9.8f)
        };
        foreach (var p in lugares)
        {
            Agarrar(Plato(c, p), "plato", 0.3f);
            float lado = p.x < 14 ? 1f : -1f;
            Agarrar(Vaso(c, p + new Vector3(lado * 0.12f, 0, 0.2f)), "vaso", 0.2f);
            Caja("Tenedor", c, p + new Vector3(0, 0.003f, -0.16f), new Vector3(0.015f, 0.005f, 0.17f), mMetal, 5f);
            Caja("Cuchillo", c, p + new Vector3(0, 0.003f, 0.16f), new Vector3(0.015f, 0.005f, 0.19f), mMetal, 5f);
        }
        Agarrar(Botella(c, new Vector3(14f, y + 0.006f, 9.2f), new Color(0.5f, 0.05f, 0.1f, 0.7f)), "botella de vino", 0.8f);
        Cilindro("Vela", c, new Vector3(14.05f, y + 0.08f, 9.55f), 0.05f, 0.16f, mBlanco);

        // vitrina
        var vit = Grupo("Vitrina", c, new Vector3(15.7f, 0, 7f), -90);
        Caja("Cuerpo", vit, new Vector3(0, 0.9f, 0), new Vector3(1.2f, 1.8f, 0.4f), mMaderaOscura);
        Caja("Vidrio", vit, new Vector3(0, 1.2f, 0.205f), new Vector3(1.1f, 1.1f, 0.01f), mVidrio, 0);
        Cuadro(c, new Vector3(12.09f, 1.6f, 10.8f), 90, new Vector2(0.7f, 0.5f), new Color(0.6f, 0.75f, 0.4f));
        Planta(c, new Vector3(15.5f, 0, 11.5f), 1.2f);
    }

    // =====================================================================
    //  BAÑO
    // =====================================================================
    static void ConstruirBano(Transform b)
    {
        // escusado
        var wc = Grupo("Escusado", b, new Vector3(8.45f, 0, 11.1f));
        Cilindro("Base", wc, new Vector3(0.1f, 0.2f, 0), 0.38f, 0.4f, mCeramica, 0);
        Cilindro("Asiento", wc, new Vector3(0.12f, 0.42f, 0), 0.44f, 0.04f, mCeramica, 1f);
        Caja("Tanque", wc, new Vector3(-0.22f, 0.62f, 0), new Vector3(0.2f, 0.45f, 0.45f), mCeramica, 0);
        Caja("Palanca", wc, new Vector3(-0.15f, 0.78f, 0.15f), new Vector3(0.06f, 0.02f, 0.02f), mMetal, 0);
        Agarrar(Cilindro("Papel_Higienico", b, new Vector3(8.23f, 0.9f, 10.97f), 0.11f, 0.1f, mBlanco, 0), "papel", 0.1f);

        // lavabo y espejo
        var lav = Grupo("Lavabo", b, new Vector3(10, 0, 11.7f));
        Cilindro("Pedestal", lav, new Vector3(0, 0.4f, 0.05f), 0.16f, 0.8f, mCeramica, 0);
        Caja("Lavamanos", lav, new Vector3(0, 0.85f, 0), new Vector3(0.6f, 0.12f, 0.45f), mCeramica, 0);
        Cilindro("Llave", lav, new Vector3(0, 0.98f, 0.15f), 0.03f, 0.14f, mMetal, 0);
        Caja("Espejo", b, new Vector3(10, 1.55f, 11.91f), new Vector3(0.6f, 0.8f, 0.02f), mEspejo, 0.5f);
        Agarrar(Caja("Jabon", b, new Vector3(10.22f, 0.93f, 11.6f), new Vector3(0.08f, 0.03f, 0.05f), NuevoMat("Jabon", new Color(0.9f, 0.6f, 0.75f)), 4f), "jabon", 0.1f);
        Agarrar(Vaso(b, new Vector3(9.8f, 0.91f, 11.6f)), "vaso de cepillos", 0.2f);

        // regadera
        Caja("Plato_Regadera", b, new Vector3(8.65f, 0.04f, 6.65f), new Vector3(1.1f, 0.08f, 1.1f), mCeramica, 0);
        Caja("Cancel", b, new Vector3(8.65f, 1.05f, 7.2f), new Vector3(1.1f, 1.9f, 0.02f), mVidrio, 0);
        Caja("Cancel_Lado", b, new Vector3(9.2f, 1.05f, 6.65f), new Vector3(0.02f, 1.9f, 1.1f), mVidrio, 0);
        Cilindro("Tubo_Regadera", b, new Vector3(8.15f, 1.9f, 6.6f), 0.03f, 0.5f, mMetal, 0);
        Cilindro("Regadera", b, new Vector3(8.25f, 2.15f, 6.6f), 0.18f, 0.03f, mMetal, 0);
        Agarrar(Botella(b, new Vector3(8.3f, 0.08f, 6.25f), new Color(0.3f, 0.6f, 0.9f, 0.8f)), "shampoo", 0.4f);

        // toalla colgada (no quedo bien derechita, asi se queda)
        Caja("Toallero", b, new Vector3(11.9f, 1.4f, 7f), new Vector3(0.06f, 0.02f, 0.6f), mMetal, 0);
        Caja("Toalla", b, new Vector3(11.87f, 1.1f, 7f), new Vector3(0.03f, 0.6f, 0.45f), NuevoMat("Toalla", new Color(0.3f, 0.7f, 0.65f)), 3f);
        Caja("Tapete_Bano", b, new Vector3(9.6f, 0.006f, 7.2f), new Vector3(0.6f, 0.012f, 0.4f), mAlfombra2, 3f);
        Cilindro("Bote", b, new Vector3(11.7f, 0.15f, 11.7f), 0.22f, 0.3f, mBlanco);
    }

    // =====================================================================
    //  RECAMARA
    // =====================================================================
    static void ConstruirRecamara(Transform r)
    {
        Caja("Alfombra", r, new Vector3(4, 0.005f, 9.6f), new Vector3(2.8f, 0.01f, 2.2f), mAlfombra2, 0.5f);

        // cama matrimonial
        var cama = Grupo("Cama", r, new Vector3(4, 0, 10.9f));
        Caja("Base", cama, new Vector3(0, 0.2f, 0), new Vector3(1.6f, 0.4f, 2.1f), mMaderaOscura, 0.3f);
        Caja("Colchon", cama, new Vector3(0, 0.5f, 0), new Vector3(1.5f, 0.2f, 2.0f), mBlanco, 0.3f);
        Caja("Cobija", cama, new Vector3(0, 0.615f, -0.3f), new Vector3(1.58f, 0.03f, 1.45f), mCobija, 1.5f);
        Caja("Cobija_Lado_A", cama, new Vector3(0.79f, 0.45f, -0.3f), new Vector3(0.03f, 0.35f, 1.45f), mCobija, 1f);
        Caja("Cobija_Lado_B", cama, new Vector3(-0.79f, 0.45f, -0.3f), new Vector3(0.03f, 0.35f, 1.45f), mCobija, 1f);
        Caja("Cabecera", cama, new Vector3(0, 0.75f, 1.02f), new Vector3(1.7f, 1.5f, 0.08f), mMaderaOscura, 0);
        Agarrar(Caja("Almohada_A", r, new Vector3(3.6f, 0.67f, 11.55f), new Vector3(0.6f, 0.13f, 0.38f), mBlanco, 0), "almohada", 0.4f);
        Agarrar(Caja("Almohada_B", r, new Vector3(4.4f, 0.67f, 11.55f), new Vector3(0.6f, 0.13f, 0.38f), mBlanco, 0), "almohada", 0.4f);
        Agarrar(Caja("Peluche", r, new Vector3(4.1f, 0.735f, 11.1f), new Vector3(0.18f, 0.2f, 0.12f), NuevoMat("Peluche", new Color(0.6f, 0.4f, 0.25f)), 0), "peluche", 0.2f);

        // burós
        for (int i = 0; i < 2; i++)
        {
            float x = i == 0 ? 2.75f : 5.25f;
            Caja("Buro_" + i, r, new Vector3(x, 0.25f, 11.7f), new Vector3(0.45f, 0.5f, 0.4f), mMaderaOscura);
            Caja("Cajon_" + i, r, new Vector3(x, 0.38f, 11.495f), new Vector3(0.12f, 0.02f, 0.02f), mMetal, 0);
        }
        var lamp = Grupo("Lampara_Buro", r, new Vector3(2.75f, 0.5f, 11.72f));
        Cilindro("Base", lamp, new Vector3(0, 0.1f, 0), 0.12f, 0.2f, mCeramica, 0);
        var foco = Cilindro("Pantalla", lamp, new Vector3(0, 0.3f, 0), 0.26f, 0.2f, mFoco, 0);
        AgregarLuz(lamp, new Vector3(0, 0.35f, -0.2f), 3.5f, 0.7f, foco);
        Agarrar(Vaso(r, new Vector3(5.15f, 0.5f, 11.65f)), "vaso de agua", 0.2f);
        Agarrar(Caja("Celular", r, new Vector3(5.35f, 0.51f, 11.75f), new Vector3(0.07f, 0.01f, 0.15f), mNegro, 6f), "celular", 0.15f);

        // ropero
        var rop = Grupo("Ropero", r, new Vector3(0.38f, 0, 8.5f), 90);
        Caja("Cuerpo", rop, new Vector3(0, 1.0f, 0), new Vector3(1.6f, 2.0f, 0.6f), mMaderaClara, 0.4f);
        Caja("Division", rop, new Vector3(0, 1.0f, 0.305f), new Vector3(0.01f, 1.9f, 0.01f), mMaderaOscura, 0);
        Caja("Manija_A", rop, new Vector3(-0.08f, 1.0f, 0.32f), new Vector3(0.02f, 0.2f, 0.03f), mMetal, 0);
        Caja("Manija_B", rop, new Vector3(0.08f, 1.0f, 0.32f), new Vector3(0.02f, 0.2f, 0.03f), mMetal, 0);
        // cajas arriba del ropero (todos tenemos cosas ahi)
        Agarrar(Caja("Caja_Zapatos", r, new Vector3(0.4f, 2.09f, 8.2f), new Vector3(0.3f, 0.18f, 0.45f), mTierra, 6f), "caja de zapatos", 0.4f);

        // escritorio
        float y = Mesa(r, "Escritorio", new Vector3(7.55f, 0, 8.3f), 0.6f, 1.2f, 0.75f, mMadera);
        Silla(r, new Vector3(6.95f, 0, 8.3f), 90, mNegro);
        // laptop
        var lap = Grupo("Laptop", r, new Vector3(7.55f, y, 8.3f), 90);
        Caja("Teclado", lap, new Vector3(0, 0.01f, 0), new Vector3(0.34f, 0.02f, 0.24f), mMetal, 0);
        var pant = Caja("Pantalla", lap, new Vector3(0, 0.12f, 0.13f), new Vector3(0.34f, 0.22f, 0.01f), mNegro, 0);
        pant.transform.localRotation = Quaternion.Euler(12, 0, 0);
        Agarrar(Taza(r, new Vector3(7.65f, y, 8.85f), new Color(0.95f, 0.95f, 0.9f)), "taza", 0.25f);
        for (int i = 0; i < 3; i++)
            Agarrar(Caja("Cuaderno_" + i, r, new Vector3(7.5f, y + 0.012f + i * 0.022f, 7.85f), new Vector3(0.22f, 0.02f, 0.28f),
                NuevoMat("Cuaderno_" + i, Color.HSVToRGB(Rand01(), 0.5f, 0.8f)), 0), "cuaderno", 0.3f);
        Agarrar(Cilindro("Pluma", r, new Vector3(7.4f, y + 0.006f, 8.6f), 0.01f, 0.14f, NuevoMat("Pluma", new Color(0.1f, 0.2f, 0.8f)), 0, true), "pluma", 0.02f);

        Cuadro(r, new Vector3(7.91f, 1.6f, 10.5f), -90, new Vector2(0.6f, 0.8f), new Color(0.75f, 0.35f, 0.5f));
        Planta(r, new Vector3(7.5f, 0, 11.5f), 0.9f);
        Caja("Mochila", r, new Vector3(6.7f, 0.2f, 7.2f), new Vector3(0.32f, 0.4f, 0.18f), NuevoMat("Mochila", new Color(0.15f, 0.25f, 0.5f)), 8f);
    }

    // =====================================================================
    //  GARAJE + COCHE
    // =====================================================================
    static void ConstruirGaraje(Transform g)
    {
        CrearCoche(g, new Vector3(19, 0, 4.4f), 180);

        // banco de trabajo
        float y = Mesa(g, "Banco_Trabajo", new Vector3(19.5f, 0, 7.55f), 2.2f, 0.7f, 0.9f, mMadera);
        Agarrar(Martillo(g, new Vector3(19.0f, y, 7.5f)), "martillo", 0.6f);
        Agarrar(Caja("Caja_Herramientas", g, new Vector3(20.2f, y + 0.1f, 7.55f), new Vector3(0.5f, 0.2f, 0.25f), mTelaRoja, 4f), "caja de herramientas", 3f);
        Caja("Tablero", g, new Vector3(19.5f, 1.6f, 7.91f), new Vector3(1.8f, 0.9f, 0.02f), mMaderaClara, 0);
        for (int i = 0; i < 5; i++)
            Caja("Herramienta_" + i, g, new Vector3(18.8f + i * 0.33f, 1.6f + Ruido(0.1f), 7.88f), new Vector3(0.04f, 0.3f + Ruido(0.08f), 0.02f), mMetal, 5f);

        // estante con botes y cajas
        var est = Grupo("Estante", g, new Vector3(21.7f, 0, 2.5f), -90);
        for (int i = 0; i < 4; i++)
            Caja("Repisa_" + i, est, new Vector3(0, 0.05f + i * 0.55f, 0), new Vector3(1.6f, 0.03f, 0.45f), mMetal, 0);
        foreach (float dx in new[] { -0.78f, 0.78f })
            foreach (float dz in new[] { -0.2f, 0.2f })
                Caja("Poste", est, new Vector3(dx, 0.85f, dz), new Vector3(0.03f, 1.7f, 0.03f), mMetal, 0);

        Agarrar(Cilindro("Pintura_A", g, new Vector3(21.72f, 0.618f + 0.12f, 2.0f), 0.22f, 0.24f, NuevoMat("Pintura_A", new Color(0.9f, 0.9f, 0.85f)), 0), "bote de pintura", 1.5f);
        Agarrar(Cilindro("Pintura_B", g, new Vector3(21.72f, 0.618f + 0.12f, 2.3f), 0.22f, 0.24f, NuevoMat("Pintura_B", new Color(0.3f, 0.5f, 0.75f)), 0), "bote de pintura", 1.5f);
        Agarrar(Caja("Caja_Carton_A", g, new Vector3(21.72f, 1.168f + 0.15f, 2.8f), new Vector3(0.4f, 0.3f, 0.35f), mTierra, 3f), "caja", 0.8f);
        Agarrar(Caja("Caja_Carton_B", g, new Vector3(21.72f, 0.068f + 0.2f, 2.6f), new Vector3(0.4f, 0.4f, 0.6f), mTierra, 3f), "caja", 1.0f);

        // llanta de refaccion recargada en la pared
        var llanta = Cilindro("Llanta_Refaccion", g, new Vector3(16.3f, 0.33f, 6.8f), 0.65f, 0.22f, mLlanta, 0);
        llanta.transform.localRotation = Quaternion.Euler(0, 0, 80);

        Agarrar(Esfera("Balon", g, new Vector3(17.0f, 0.115f, 1.0f), 0.22f, mBlanco), "balon", 0.4f);
    }

    static void CrearCoche(Transform padre, Vector3 pos, float rotY)
    {
        var coche = Grupo("Coche", padre, pos, rotY);
        var c = coche.gameObject.AddComponent<Coche>();

        Caja("Carroceria", coche, new Vector3(0, 0.6f, 0), new Vector3(1.75f, 0.55f, 4.0f), mCoche, 0);
        Caja("Cofre", coche, new Vector3(0, 0.88f, 1.35f), new Vector3(1.7f, 0.04f, 1.2f), mCoche, 0);
        Caja("Cabina_Vidrios", coche, new Vector3(0, 1.1f, -0.25f), new Vector3(1.55f, 0.48f, 2.0f), mVidrio, 0);
        Caja("Techo", coche, new Vector3(0, 1.36f, -0.3f), new Vector3(1.58f, 0.05f, 1.8f), mCoche, 0);
        foreach (float x in new[] { -0.76f, 0.76f })
        {
            Caja("Poste_Del", coche, new Vector3(x, 1.1f, 0.7f), new Vector3(0.05f, 0.5f, 0.08f), mCoche, 0);
            Caja("Poste_Med", coche, new Vector3(x, 1.1f, -0.25f), new Vector3(0.05f, 0.5f, 0.08f), mCoche, 0);
            Caja("Poste_Tras", coche, new Vector3(x, 1.1f, -1.2f), new Vector3(0.05f, 0.5f, 0.08f), mCoche, 0);
            Caja("Espejo", coche, new Vector3(x * 1.2f, 0.98f, 0.62f), new Vector3(0.15f, 0.1f, 0.06f), mCoche, 0);
            Caja("Manija", coche, new Vector3(x * 1.16f, 0.78f, 0.1f), new Vector3(0.02f, 0.03f, 0.14f), mMetal, 0);
        }
        Caja("Defensa_Del", coche, new Vector3(0, 0.4f, 2.03f), new Vector3(1.8f, 0.18f, 0.12f), mNegro, 0);
        Caja("Defensa_Tras", coche, new Vector3(0, 0.4f, -2.03f), new Vector3(1.8f, 0.18f, 0.12f), mNegro, 0);
        Caja("Parrilla", coche, new Vector3(0, 0.62f, 2.005f), new Vector3(0.7f, 0.15f, 0.02f), mNegro, 0);
        Caja("Placa", coche, new Vector3(0, 0.6f, -2.01f), new Vector3(0.4f, 0.12f, 0.02f), mBlanco, 0);
        Caja("Volante", coche, new Vector3(-0.38f, 1.0f, 0.4f), new Vector3(0.35f, 0.35f, 0.03f), mNegro, 0).transform.localRotation = Quaternion.Euler(-30, 0, 0);
        Caja("Asiento_Piloto", coche, new Vector3(-0.38f, 0.95f, -0.2f), new Vector3(0.5f, 0.15f, 0.5f), mTela, 0);
        Caja("Asiento_Copiloto", coche, new Vector3(0.38f, 0.95f, -0.2f), new Vector3(0.5f, 0.15f, 0.5f), mTela, 0);

        // llantas
        foreach (float x in new[] { -0.82f, 0.82f })
            foreach (float z in new[] { -1.3f, 1.3f })
            {
                var ll = Cilindro("Llanta", coche, new Vector3(x, 0.33f, z), 0.66f, 0.26f, mLlanta, 0);
                ll.transform.localRotation = Quaternion.Euler(0, 0, 90);
                var rin = Cilindro("Rin", coche, new Vector3(x + Mathf.Sign(x) * 0.13f, 0.33f, z), 0.36f, 0.02f, mMetal, 0);
                rin.transform.localRotation = Quaternion.Euler(0, 0, 90);
            }

        // faros
        var faros = new List<Light>();
        foreach (float x in new[] { -0.6f, 0.6f })
        {
            Caja("Faro", coche, new Vector3(x, 0.72f, 2.0f), new Vector3(0.35f, 0.12f, 0.03f), mLuzBlanca, 0);
            var l = new GameObject("Luz_Faro").AddComponent<Light>();
            l.transform.SetParent(coche, false);
            l.transform.localPosition = new Vector3(x, 0.72f, 2.1f);
            l.type = LightType.Spot; l.range = 15; l.spotAngle = 50; l.intensity = 2.5f;
            l.color = new Color(1f, 0.97f, 0.85f);
            faros.Add(l);
        }
        var calaveras = new List<Renderer>();
        foreach (float x in new[] { -0.65f, 0.65f })
            calaveras.Add(Caja("Calavera", coche, new Vector3(x, 0.72f, -2.0f), new Vector3(0.3f, 0.12f, 0.03f), mLuzRoja, 0).GetComponent<Renderer>());
        c.faros = faros.ToArray();
        c.calaveras = calaveras.ToArray();
    }

    // =====================================================================
    //  EXTERIOR
    // =====================================================================
    static void ConstruirExterior(Transform e)
    {
        Caja("Pasto", e, new Vector3(9, -0.12f, 4), new Vector3(70, 0.2f, 60), mPasto, 0);
        Caja("Camino_Entrada", e, new Vector3(6.5f, -0.01f, -4.5f), new Vector3(1.4f, 0.02f, 9f), mConcreto, 0);
        Caja("Cochera_Entrada", e, new Vector3(19, -0.01f, -4.5f), new Vector3(3.8f, 0.02f, 9f), mConcreto, 0);
        Caja("Escalon", e, new Vector3(6.5f, -0.01f, -0.4f), new Vector3(1.6f, 0.04f, 0.7f), mConcreto, 0);
        Caja("Banqueta", e, new Vector3(9, -0.01f, -9.5f), new Vector3(60, 0.03f, 1.6f), mConcreto, 0);
        Caja("Calle", e, new Vector3(9, -0.015f, -14f), new Vector3(60, 0.02f, 7.4f), mNegro, 0);

        // cerca del frente, palito por palito
        for (float x = -6; x <= 26; x += 0.5f)
        {
            if (x > 5.4f && x < 7.6f) continue;   // hueco del camino
            if (x > 16.8f && x < 21.2f) continue; // hueco de la cochera
            float alto = 0.9f + Ruido(0.05f);
            Caja("Tabla_Cerca", e, new Vector3(x, alto / 2, -8.5f), new Vector3(0.09f, alto, 0.03f), mBlanco, 3f);
        }
        Caja("Travesano_A", e, new Vector3(-0.3f, 0.6f, -8.53f), new Vector3(11.5f, 0.06f, 0.02f), mBlanco, 0.3f);
        Caja("Travesano_B", e, new Vector3(12.2f, 0.6f, -8.53f), new Vector3(9.3f, 0.06f, 0.02f), mBlanco, 0.3f);
        Caja("Travesano_C", e, new Vector3(23.6f, 0.6f, -8.53f), new Vector3(4.8f, 0.06f, 0.02f), mBlanco, 0.3f);

        // arboles
        Arbol(e, new Vector3(-3, 0, -3), 1.1f);
        Arbol(e, new Vector3(2, 0, -6), 0.8f);
        Arbol(e, new Vector3(12, 0, -5), 1.0f);
        Arbol(e, new Vector3(-4, 0, 9), 1.3f);
        Arbol(e, new Vector3(25, 0, 6), 0.9f);
        Arbol(e, new Vector3(10, 0, 17), 1.2f);

        // arbustos frente a la casa
        for (int i = 0; i < 7; i++)
        {
            float x = 0.6f + i * 0.75f;
            if (x > 5.7f) break;
            Esfera("Arbusto", e, new Vector3(x, 0.25f, -0.5f), 0.65f + Ruido(0.12f), mHojas);
        }
        for (int i = 0; i < 9; i++)
            Esfera("Arbusto", e, new Vector3(8.0f + i * 0.85f, 0.25f, -0.5f), 0.6f + Ruido(0.12f), mHojas);

        // buzon
        Caja("Poste_Buzon", e, new Vector3(8.2f, 0.5f, -8.0f), new Vector3(0.08f, 1.0f, 0.08f), mMadera, 2f);
        Caja("Buzon", e, new Vector3(8.2f, 1.08f, -8.0f), new Vector3(0.22f, 0.2f, 0.45f), mMetal, 2f);
        Caja("Banderita", e, new Vector3(8.32f, 1.2f, -7.9f), new Vector3(0.02f, 0.14f, 0.06f), mTelaRoja, 0);

        // letrero de bienvenida, hecho con TextMesh
        Caja("Letrero", e, new Vector3(5.2f, 0.9f, -2.0f), new Vector3(0.9f, 0.45f, 0.04f), mMaderaClara, 3f);
        Caja("Poste_Letrero", e, new Vector3(5.2f, 0.35f, -1.98f), new Vector3(0.06f, 0.7f, 0.06f), mMaderaOscura, 2f);
        var txt = new GameObject("Texto_Letrero");
        txt.transform.SetParent(e, false);
        txt.transform.localPosition = new Vector3(5.2f, 0.9f, -2.03f);
        txt.transform.localScale = Vector3.one * 0.05f;
        var tm = txt.AddComponent<TextMesh>();
        tm.text = "Bienvenidos";
        tm.fontSize = 40;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.color = new Color(0.25f, 0.15f, 0.08f);
        var fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        tm.font = fuente;
        txt.GetComponent<MeshRenderer>().sharedMaterial = fuente.material;

        // patio de atras: mesa y asador
        float y = Mesa(e, "Mesa_Patio", new Vector3(6, 0, 15), 1.2f, 1.2f, 0.74f, mMadera);
        Agarrar(Vaso(e, new Vector3(5.8f, y, 14.8f)), "vaso", 0.2f);
        Agarrar(Vaso(e, new Vector3(6.2f, y, 15.2f)), "vaso", 0.2f);
        var asador = Grupo("Asador", e, new Vector3(9, 0, 15.5f));
        Cilindro("Patas", asador, new Vector3(0, 0.4f, 0), 0.06f, 0.8f, mNegro, 0);
        Esfera("Cuerpo", asador, new Vector3(0, 0.85f, 0), 0.55f, mNegro);
    }

    // =====================================================================
    //  LUZ, JUGADOR
    // =====================================================================
    static void ConfigurarIluminacion()
    {
        var sol = new GameObject("Sol").AddComponent<Light>();
        sol.type = LightType.Directional;
        sol.intensity = 1.1f;
        sol.color = new Color(1f, 0.96f, 0.88f);
        sol.shadows = LightShadows.Soft;
        sol.transform.rotation = Quaternion.Euler(48, -35, 0);
        RenderSettings.sun = sol;

        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.55f, 0.6f, 0.7f);
        RenderSettings.ambientEquatorColor = new Color(0.42f, 0.42f, 0.4f);
        RenderSettings.ambientGroundColor = new Color(0.25f, 0.22f, 0.2f);
        RenderSettings.skybox = AssetDatabase.GetBuiltinExtraResource<Material>("Default-Skybox.mat");
    }

    static void CrearJugador()
    {
        var jugador = new GameObject("Jugador");
        jugador.transform.position = new Vector3(6.5f, 0.05f, -6f);
        var cc = jugador.AddComponent<CharacterController>();
        cc.height = 1.75f;
        cc.radius = 0.3f;
        cc.center = new Vector3(0, 0.875f, 0);
        cc.stepOffset = 0.3f;

        var cam = new GameObject("Camara");
        cam.tag = "MainCamera";
        cam.transform.SetParent(jugador.transform, false);
        cam.transform.localPosition = new Vector3(0, 1.62f, 0);
        var c = cam.AddComponent<Camera>();
        c.nearClipPlane = 0.05f;
        c.fieldOfView = 70;
        cam.AddComponent<AudioListener>();
        cam.AddComponent<InteraccionJugador>();

        var j = jugador.AddComponent<JugadorPrimeraPersona>();
        j.camara = cam.transform;
    }

    // =====================================================================
    //  HELPERS PARA ARMAR COSAS
    // =====================================================================
    static float Rand01() => (float)rnd.NextDouble();
    static float Ruido(float cantidad) => (Rand01() * 2f - 1f) * cantidad;

    static Transform Grupo(string nombre, Transform padre)
    {
        var g = new GameObject(nombre).transform;
        g.SetParent(padre, false);
        return g;
    }

    // grupos de muebles: quedan con un pelito de giro, como si los hubieran movido a mano
    static Transform Grupo(string nombre, Transform padre, Vector3 pos, float rotY = 0)
    {
        var g = Grupo(nombre, padre);
        g.localPosition = pos;
        g.localRotation = Quaternion.Euler(0, rotY + Ruido(1.5f), 0);
        return g;
    }

    // "chueco" controla que tan imperfecto queda: 0 = perfectamente derecho
    static GameObject Caja(string nombre, Transform padre, Vector3 centro, Vector3 tam, Material mat, float chueco = 1f)
    {
        return Primitiva(PrimitiveType.Cube, nombre, padre, centro, tam, mat, chueco);
    }

    static GameObject Cilindro(string nombre, Transform padre, Vector3 centro, float diametro, float alto, Material mat, float chueco = 1f, bool acostado = false)
    {
        var go = Primitiva(PrimitiveType.Cylinder, nombre, padre, centro, new Vector3(diametro, alto / 2f, diametro), mat, chueco);
        if (acostado) go.transform.localRotation = Quaternion.Euler(0, Ruido(40), 90);
        // el collider de capsula se ve raro en cilindros chaparros
        Object.DestroyImmediate(go.GetComponent<Collider>());
        var mc = go.AddComponent<MeshCollider>();
        mc.convex = true;
        return go;
    }

    static GameObject Esfera(string nombre, Transform padre, Vector3 centro, float diametro, Material mat)
    {
        return Primitiva(PrimitiveType.Sphere, nombre, padre, centro, Vector3.one * diametro, mat, 2f);
    }

    static GameObject Primitiva(PrimitiveType tipo, string nombre, Transform padre, Vector3 centro, Vector3 tam, Material mat, float chueco)
    {
        var go = GameObject.CreatePrimitive(tipo);
        go.name = nombre;
        go.transform.SetParent(padre, false);
        go.transform.localPosition = centro;
        if (chueco > 0)
        {
            go.transform.localRotation = Quaternion.Euler(Ruido(0.35f) * chueco, Ruido(1.2f) * chueco, Ruido(0.35f) * chueco);
            tam = Vector3.Scale(tam, Vector3.one + new Vector3(Ruido(0.012f), Ruido(0.012f), Ruido(0.012f)) * chueco);
        }
        go.transform.localScale = tam;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    static GameObject Agarrar(GameObject go, string nombre, float masa)
    {
        // los que se agarran no pueden estar inclinados porque se caen solos al dar Play
        var e = go.transform.localEulerAngles;
        if (go.GetComponent<MeshFilter>().sharedMesh.name != "Cylinder" || e.z < 80 || e.z > 100)
            go.transform.localRotation = Quaternion.Euler(0, e.y, 0);
        var rb = go.GetComponent<Rigidbody>();
        if (rb == null) rb = go.AddComponent<Rigidbody>();
        rb.mass = masa;
        var a = go.AddComponent<Agarrable>();
        a.nombreVisible = nombre;
        return go;
    }

    static void Pared(Transform padre, string nombre, Vector3 a, Vector3 b, Material mat, params HuecoPared[] huecos)
    {
        var grupo = Grupo(nombre, padre);
        grupo.localRotation = Quaternion.identity;
        Vector3 dir = b - a;
        float L = dir.magnitude;
        dir /= L;
        bool enX = Mathf.Abs(dir.x) > 0.5f;
        // estiramos las paredes en X para que cierren bien las esquinas
        if (enX) { a -= dir * GROSOR / 2; L += GROSOR; }
        float extra = enX ? GROSOR / 2 : 0;

        System.Array.Sort(huecos, (h1, h2) => h1.centro.CompareTo(h2.centro));
        float cursor = 0;
        int n = 0;
        foreach (var h in huecos)
        {
            float d0 = h.centro + extra - h.ancho / 2;
            float d1 = h.centro + extra + h.ancho / 2;
            Segmento(grupo, a, dir, enX, cursor, d0, 0, ALTO_PARED, mat, n++);
            Segmento(grupo, a, dir, enX, d0, d1, 0, h.baseY, mat, n++);
            Segmento(grupo, a, dir, enX, d0, d1, h.baseY + h.alto, ALTO_PARED, mat, n++);
            if (h.vidrio)
            {
                Vector3 c = a + dir * ((d0 + d1) / 2) + Vector3.up * (h.baseY + h.alto / 2);
                Caja("Vidrio", grupo, c, enX ? new Vector3(h.ancho, h.alto, 0.02f) : new Vector3(0.02f, h.alto, h.ancho), mVidrio, 0);
                Vector3 cs = a + dir * ((d0 + d1) / 2) + Vector3.up * (h.baseY - 0.02f);
                Caja("Repisa_Ventana", grupo, cs, enX ? new Vector3(h.ancho + 0.1f, 0.04f, GROSOR + 0.08f) : new Vector3(GROSOR + 0.08f, 0.04f, h.ancho + 0.1f), mBlanco, 0);
                Vector3 cm = a + dir * ((d0 + d1) / 2) + Vector3.up * (h.baseY + h.alto / 2);
                Caja("Marco_Ventana", grupo, cm, enX ? new Vector3(0.04f, h.alto, GROSOR + 0.02f) : new Vector3(GROSOR + 0.02f, h.alto, 0.04f), mBlanco, 0);
            }
            cursor = d1;
        }
        Segmento(grupo, a, dir, enX, cursor, L, 0, ALTO_PARED, mat, n);
    }

    static void Segmento(Transform padre, Vector3 a, Vector3 dir, bool enX, float d0, float d1, float y0, float y1, Material mat, int n)
    {
        if (d1 - d0 < 0.01f || y1 - y0 < 0.01f) return;
        Vector3 c = a + dir * ((d0 + d1) / 2) + Vector3.up * ((y0 + y1) / 2);
        Vector3 s = enX ? new Vector3(d1 - d0, y1 - y0, GROSOR) : new Vector3(GROSOR, y1 - y0, d1 - d0);
        Caja("Muro_" + n, padre, c, s, mat, 0);
    }

    struct HuecoPared { public float centro, ancho, baseY, alto; public bool vidrio; }

    static HuecoPared Hueco(float centro, float ancho, float alto = 2.15f) =>
        new HuecoPared { centro = centro, ancho = ancho, baseY = 0, alto = alto };

    static HuecoPared Ventana(float centro, float ancho = 1.2f, float baseY = 0.9f, float alto = 1.1f) =>
        new HuecoPared { centro = centro, ancho = ancho, baseY = baseY, alto = alto, vidrio = true };

    static Puerta PuertaGiratoria(Transform padre, string nombre, Vector3 bisagra, float rotY, float ancho, Material mat)
    {
        var piv = new GameObject(nombre).transform;
        piv.SetParent(padre, false);
        piv.localPosition = bisagra;
        piv.localRotation = Quaternion.Euler(0, rotY, 0);
        float w = ancho - 0.04f;
        Caja("Hoja", piv, new Vector3(w / 2 + 0.02f, 1.07f, 0), new Vector3(w, 2.12f, 0.05f), mat, 0);
        Esfera("Perilla_A", piv, new Vector3(w - 0.08f, 1.0f, 0.05f), 0.06f, mMetal);
        Esfera("Perilla_B", piv, new Vector3(w - 0.08f, 1.0f, -0.05f), 0.06f, mMetal);
        return piv.gameObject.AddComponent<Puerta>();
    }

    static void FocoTecho(Transform padre, string nombre, Vector3 pos)
    {
        var g = Grupo(nombre, padre, pos);
        Cilindro("Cable", g, new Vector3(0, ALTO_PARED - 0.15f, 0), 0.015f, 0.3f, mNegro, 0);
        var foco = Esfera("Foco", g, new Vector3(0, ALTO_PARED - 0.35f, 0), 0.18f, mFoco);
        AgregarLuz(g, new Vector3(0, ALTO_PARED - 0.5f, 0), 7f, 1.1f, foco);
    }

    static void AgregarLuz(Transform padre, Vector3 pos, float rango, float intensidad, GameObject foco)
    {
        var l = new GameObject("Luz").AddComponent<Light>();
        l.transform.SetParent(padre, false);
        l.transform.localPosition = pos;
        l.type = LightType.Point;
        l.range = rango;
        l.intensity = intensidad;
        l.color = new Color(1f, 0.9f, 0.75f);
        var li = padre.gameObject.AddComponent<LamparaInteractiva>();
        li.luz = l;
        li.foco = foco.GetComponent<Renderer>();
    }

    static float Mesa(Transform padre, string nombre, Vector3 pos, float tamX, float tamZ, float alto, Material mat)
    {
        var g = Grupo(nombre, padre, pos);
        g.localRotation = Quaternion.identity; // las mesas derechas, si no las cosas encima se resbalan
        Caja("Cubierta", g, new Vector3(0, alto - 0.025f, 0), new Vector3(tamX, 0.05f, tamZ), mat, 0);
        float px = tamX / 2 - 0.06f, pz = tamZ / 2 - 0.06f;
        foreach (float x in new[] { -px, px })
            foreach (float z in new[] { -pz, pz })
                Caja("Pata", g, new Vector3(x, (alto - 0.05f) / 2, z), new Vector3(0.06f, alto - 0.05f, 0.06f), mat, 1.5f);
        return pos.y + alto;
    }

    static void Silla(Transform padre, Vector3 pos, float rotY, Material mat)
    {
        var g = Grupo("Silla", padre, pos, rotY + Ruido(6));
        Caja("Asiento", g, new Vector3(0, 0.45f, 0), new Vector3(0.42f, 0.04f, 0.42f), mat, 0.5f);
        Caja("Respaldo", g, new Vector3(0, 0.75f, -0.19f), new Vector3(0.42f, 0.55f, 0.04f), mat, 0.8f);
        foreach (float x in new[] { -0.18f, 0.18f })
            foreach (float z in new[] { -0.18f, 0.18f })
                Caja("Pata", g, new Vector3(x, 0.22f, z), new Vector3(0.04f, 0.44f, 0.04f), mat, 1.5f);
    }

    static GameObject Vaso(Transform padre, Vector3 sobre)
    {
        return Cilindro("Vaso", padre, sobre + new Vector3(Ruido(0.02f), 0.06f + 0.003f, Ruido(0.02f)), 0.07f, 0.12f, mVidrio, 0);
    }

    static GameObject Plato(Transform padre, Vector3 sobre)
    {
        return Cilindro("Plato", padre, sobre + new Vector3(0, 0.01f + 0.003f, 0), 0.24f, 0.02f, mPlato, 0);
    }

    static GameObject Botella(Transform padre, Vector3 sobre, Color color)
    {
        var mat = NuevoMat("Botella_" + ColorUtility.ToHtmlStringRGB(color), color, 0.9f, 0, color.a < 1);
        var b = Cilindro("Botella", padre, sobre + new Vector3(0, 0.12f + 0.003f, 0), 0.08f, 0.24f, mat, 0);
        var cuello = Cilindro("Cuello", b.transform, new Vector3(0, 1.3f, 0), 0.4f, 0.6f, mat, 0);
        Object.DestroyImmediate(cuello.GetComponent<Collider>());
        return b;
    }

    static GameObject Taza(Transform padre, Vector3 sobre, Color color)
    {
        var mat = NuevoMat("Taza_" + ColorUtility.ToHtmlStringRGB(color), color, 0.6f);
        var t = Cilindro("Taza", padre, sobre + new Vector3(0, 0.05f + 0.003f, 0), 0.08f, 0.1f, mat, 0);
        var asa = Caja("Asa", t.transform, new Vector3(0.6f, 0, 0), new Vector3(0.25f, 1.1f, 0.2f), mat, 0);
        Object.DestroyImmediate(asa.GetComponent<Collider>());
        return t;
    }

    static GameObject Martillo(Transform padre, Vector3 sobre)
    {
        var m = Caja("Martillo", padre, sobre + new Vector3(0, 0.016f, 0), new Vector3(0.3f, 0.03f, 0.03f), mMadera, 0);
        var cabeza = Caja("Cabeza", m.transform, new Vector3(0.5f, 0, 0), new Vector3(0.1f, 1.2f, 4f), mMetal, 0);
        Object.DestroyImmediate(cabeza.GetComponent<Collider>());
        return m;
    }

    static void Frutero(Transform padre, Vector3 sobre)
    {
        Cilindro("Frutero", padre, sobre + new Vector3(0, 0.03f, 0), 0.32f, 0.06f, mCeramica, 0);
        Color[] colores = { new Color(0.85f, 0.1f, 0.1f), new Color(0.95f, 0.85f, 0.15f), new Color(1f, 0.55f, 0.1f), new Color(0.4f, 0.75f, 0.2f), new Color(0.85f, 0.15f, 0.1f) };
        string[] nombres = { "manzana", "limon", "naranja", "pera", "manzana" };
        for (int i = 0; i < colores.Length; i++)
        {
            float ang = i * Mathf.PI * 2 / colores.Length + Ruido(0.2f);
            Vector3 p = sobre + new Vector3(Mathf.Cos(ang) * 0.08f, 0.06f + 0.045f + 0.005f, Mathf.Sin(ang) * 0.08f);
            var f = Esfera("Fruta_" + nombres[i], padre, p, 0.085f + Ruido(0.01f), NuevoMat("Fruta_" + i, colores[i], 0.5f));
            Agarrar(f, nombres[i], 0.15f);
        }
    }

    static void Librero(Transform padre, Vector3 pos, float rotY)
    {
        var g = Grupo("Librero", padre, pos, rotY);
        g.localRotation = Quaternion.Euler(0, rotY, 0);
        Caja("Lado_A", g, new Vector3(-0.6f, 0.9f, 0), new Vector3(0.03f, 1.8f, 0.32f), mMadera, 0);
        Caja("Lado_B", g, new Vector3(0.6f, 0.9f, 0), new Vector3(0.03f, 1.8f, 0.32f), mMadera, 0);
        Caja("Fondo", g, new Vector3(0, 0.9f, -0.15f), new Vector3(1.2f, 1.8f, 0.02f), mMadera, 0);
        for (int i = 0; i < 5; i++)
        {
            float y = 0.02f + i * 0.44f;
            Caja("Repisa_" + i, g, new Vector3(0, y, 0), new Vector3(1.2f, 0.03f, 0.32f), mMadera, 0);
            if (i == 4) break;
            // libros de diferentes tamaños y colores, algunos acostados
            float x = -0.55f;
            while (x < 0.5f)
            {
                float grosor = 0.03f + Rand01() * 0.03f;
                float alto = 0.2f + Rand01() * 0.12f;
                if (Rand01() < 0.15f) { x += 0.08f; continue; } // huequito
                var mat = NuevoMat("Libro_" + (rnd.Next(8)), Color.HSVToRGB(rnd.Next(8) / 8f, 0.55f, 0.65f));
                var libro = Caja("Libro", g, new Vector3(x + grosor / 2, y + 0.015f + alto / 2 + 0.003f, 0.01f), new Vector3(grosor, alto, 0.22f), mat, 0);
                Agarrar(libro, "libro", 0.4f);
                x += grosor + 0.004f;
            }
        }
    }

    static void Planta(Transform padre, Vector3 pos, float tam)
    {
        var g = Grupo("Planta", padre, pos);
        Cilindro("Maceta", g, new Vector3(0, 0.18f * tam, 0), 0.3f * tam, 0.36f * tam, mTierra, 0);
        for (int i = 0; i < 4; i++)
            Esfera("Hojas", g, new Vector3(Ruido(0.1f), (0.45f + i * 0.12f) * tam, Ruido(0.1f)), (0.4f - i * 0.06f) * tam, mHojas);
    }

    static void Arbol(Transform padre, Vector3 pos, float tam)
    {
        var g = Grupo("Arbol", padre, pos);
        Cilindro("Tronco", g, new Vector3(0, 1.2f * tam, 0), 0.3f * tam, 2.4f * tam, mTronco, 2f);
        for (int i = 0; i < 4; i++)
            Esfera("Copa", g, new Vector3(Ruido(0.6f) * tam, (2.6f + Rand01() * 0.8f) * tam, Ruido(0.6f) * tam), (1.6f + Rand01() * 0.6f) * tam, mHojas);
    }

    static void Cuadro(Transform padre, Vector3 pos, float rotY, Vector2 tam, Color color)
    {
        var g = Grupo("Cuadro", padre, pos, rotY);
        g.localRotation = Quaternion.Euler(0, rotY, Ruido(2f)); // ningun cuadro queda derecho
        Caja("Marco", g, Vector3.zero, new Vector3(tam.x, tam.y, 0.03f), mMaderaOscura, 0);
        Caja("Pintura", g, new Vector3(0, 0, 0.017f), new Vector3(tam.x - 0.08f, tam.y - 0.08f, 0.005f), NuevoMat("Pintura_" + ColorUtility.ToHtmlStringRGB(color), color, 0.1f), 0);
        // "manchas" de la pintura
        for (int i = 0; i < 3; i++)
            Caja("Trazo", g, new Vector3(Ruido(tam.x * 0.3f), Ruido(tam.y * 0.3f), 0.021f),
                new Vector3(tam.x * (0.15f + Rand01() * 0.2f), tam.y * (0.1f + Rand01() * 0.2f), 0.003f),
                NuevoMat("Trazo_" + i, Color.HSVToRGB(Rand01(), 0.5f, 0.85f)), 8f);
    }

    // =====================================================================
    //  MATERIALES
    // =====================================================================
    static void CrearMateriales()
    {
        mPared = NuevoMat("Pared", new Color(0.93f, 0.89f, 0.8f));
        mParedExt = NuevoMat("Pared_Exterior", new Color(0.85f, 0.72f, 0.55f));
        mMadera = NuevoMat("Madera", new Color(0.55f, 0.36f, 0.2f), 0.3f);
        mMaderaClara = NuevoMat("Madera_Clara", new Color(0.78f, 0.62f, 0.42f), 0.3f);
        mMaderaOscura = NuevoMat("Madera_Oscura", new Color(0.32f, 0.2f, 0.12f), 0.35f);
        mPiso = NuevoMat("Piso_Madera", new Color(0.62f, 0.45f, 0.3f), 0.45f);
        mAzulejo = NuevoMat("Azulejo", new Color(0.88f, 0.9f, 0.9f), 0.7f);
        mConcreto = NuevoMat("Concreto", new Color(0.6f, 0.6f, 0.58f), 0.1f);
        mBlanco = NuevoMat("Blanco", new Color(0.95f, 0.95f, 0.93f));
        mNegro = NuevoMat("Negro", new Color(0.08f, 0.08f, 0.08f), 0.5f);
        mVidrio = NuevoMat("Vidrio", new Color(0.7f, 0.85f, 0.95f, 0.3f), 0.95f, 0f, true);
        mMetal = NuevoMat("Metal", new Color(0.7f, 0.7f, 0.72f), 0.75f, 0.9f);
        mTela = NuevoMat("Tela_Sillon", new Color(0.35f, 0.4f, 0.5f), 0.05f);
        mTelaRoja = NuevoMat("Tela_Roja", new Color(0.65f, 0.15f, 0.15f), 0.05f);
        mPasto = NuevoMat("Pasto", new Color(0.3f, 0.55f, 0.22f), 0.05f);
        mTierra = NuevoMat("Carton_Tierra", new Color(0.6f, 0.42f, 0.25f), 0.1f);
        mHojas = NuevoMat("Hojas", new Color(0.2f, 0.45f, 0.18f), 0.1f);
        mTronco = NuevoMat("Tronco", new Color(0.35f, 0.24f, 0.15f), 0.1f);
        mCoche = NuevoMat("Pintura_Coche", new Color(0.7f, 0.08f, 0.1f), 0.85f, 0.4f);
        mLlanta = NuevoMat("Llanta", new Color(0.05f, 0.05f, 0.05f), 0.2f);
        mLuzBlanca = NuevoMat("Faro", new Color(1f, 1f, 0.95f), 0.9f);
        mLuzRoja = NuevoMat("Calavera", new Color(0.6f, 0.05f, 0.05f), 0.9f);
        mCeramica = NuevoMat("Ceramica", new Color(0.97f, 0.97f, 0.97f), 0.85f);
        mGranito = NuevoMat("Granito", new Color(0.25f, 0.24f, 0.26f), 0.8f);
        mTecho = NuevoMat("Teja", new Color(0.55f, 0.22f, 0.15f), 0.2f);
        mAlfombra = NuevoMat("Alfombra", new Color(0.55f, 0.35f, 0.3f), 0f);
        mAlfombra2 = NuevoMat("Alfombra_Azul", new Color(0.3f, 0.4f, 0.6f), 0f);
        mCobija = NuevoMat("Cobija", new Color(0.4f, 0.55f, 0.45f), 0.05f);
        mEspejo = NuevoMat("Espejo", new Color(0.85f, 0.9f, 0.95f), 1f, 1f);
        mPlato = NuevoMat("Plato", new Color(0.97f, 0.96f, 0.92f), 0.8f);
        mFoco = NuevoMat("Foco", new Color(1f, 0.95f, 0.85f), 0.5f);
        mFoco.EnableKeyword("_EMISSION");
        mFoco.SetColor("_EmissionColor", new Color(1f, 0.9f, 0.7f));
    }

    static Material NuevoMat(string nombre, Color color, float suavidad = 0.2f, float metal = 0f, bool transparente = false)
    {
        if (mats.TryGetValue(nombre, out var existente)) return existente;

        string ruta = CARPETA + "/Materiales/" + nombre + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (m == null)
        {
            m = new Material(Shader.Find("Standard"));
            AssetDatabase.CreateAsset(m, ruta);
        }
        m.color = color;
        m.SetFloat("_Glossiness", suavidad);
        m.SetFloat("_Metallic", metal);
        if (transparente)
        {
            m.SetFloat("_Mode", 3);
            m.SetOverrideTag("RenderType", "Transparent");
            m.SetInt("_SrcBlend", (int)BlendMode.One);
            m.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            m.SetInt("_ZWrite", 0);
            m.DisableKeyword("_ALPHATEST_ON");
            m.DisableKeyword("_ALPHABLEND_ON");
            m.EnableKeyword("_ALPHAPREMULTIPLY_ON");
            m.renderQueue = 3000;
        }
        EditorUtility.SetDirty(m);
        mats[nombre] = m;
        return m;
    }
}
