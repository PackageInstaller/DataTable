__reload_all = true
local System = require("System.System")
local readonly = System.readonly
local Text_LoadingTips = readonly({
  LoadingTips_17465_LoadingTips = {
    Text = "La afinidad se refiere al nivel de conexión espiritual entre el investigador, el guardián y su despertador asociado.\nCuanto mayor sea la afinidad, más profundo será el entendimiento entre el investigador, el guardián y el despertador, y más estrecha será la relación de confianza"
  },
  LoadingTips_17466_LoadingTips = {
    Text = "En el dominio, las emociones, pensamientos, ideas y obsesiones pueden tener proyecciones observables. Estas proyecciones son generalmente objetos ilusorios, son engaños de la dimensión espiritual a los sentidos de los individuos de la dimensión real"
  },
  LoadingTips_17467_LoadingTips = {
    Text = "El transferidor de gnosis es un instrumento especial integrado en las maletas de los investigadores y guardianes, que puede transferir la conciencia espiritual a cartas de alta dimensión que solo pueden ser vistas a través de un dispositivo de observación: carta de comando"
  },
  LoadingTips_17468_LoadingTips = {
    Text = "La grieta de disolución, una vez formada, no puede reducirse ni detenerse.\nMedios comunes no pueden afectar a la grieta de disolución, pero la llave de plata puede suprimir e incluso \"cerrar\" la grieta en cierta medida"
  },
  LoadingTips_17469_LoadingTips = {
    Text = "La mayoría de los individuos afectados por la corrosión también experimentan alteraciones mentales, como paranoia, TOC, euforia, y pérdida de memoria"
  },
  LoadingTips_17470_LoadingTips = {
    Text = "La disolución puede ocurrir en organismos orgánicos como humanos, animales y plantas, y también puede presentarse en minerales y metales.\nActualmente no se ha encontrado ninguna sustancia que sea inmune al fenómeno de la disolución"
  },
  LoadingTips_17471_LoadingTips = {
    Text = "La mayoría de los humanos no pueden observar el fenómeno de disolución a simple vista"
  },
  LoadingTips_17472_LoadingTips = {
    Text = "Dependiendo de las anomalías, los cuerpos disueltos se pueden clasificar en diferentes tipos. Los más comunes son los cuerpos disueltos de cooperación, interferencia y compuestos"
  },
  LoadingTips_17473_LoadingTips = {
    Text = "La manifestación del fenómeno de disolución en la materia se manifiesta como uno o varios pequeños agujeros en forma de triángulo invertido.\nEl tamaño de estos agujeros varía entre 3mm y 1cm, y a medida que avanza la disolución, la marca de disolución se expande gradualmente"
  },
  LoadingTips_17474_LoadingTips = {
    Text = "La corrosión es un fenómeno de disolución especial de la materia, con características regionales"
  },
  LoadingTips_17475_LoadingTips = {
    Text = "Una vez que el fenómeno de disolución alcanza una cierta etapa, existe una probabilidad de que surjan organismos adicionales de la marca de disolución.\nPueden ser extremidades adicionales, tentáculos, o incluso engranajes y metales"
  },
  LoadingTips_17476_LoadingTips = {
    Text = "La baba de disolución es hidrofóbica, no permeable al agua y difícil de disolver en ella, con una viscosidad media y cierta elasticidad.\nHace cientos de años, imprudentes humanos intentaron usarla como materia prima para la industria y el arte"
  },
  LoadingTips_17477_LoadingTips = {
    Text = "\"Bienvenido al granero——aquí hay más archivos y menos funerales.\"\nLa oficina de archivos CMT, por su naturaleza aislada, es apodada\"granero\"por la gente del comité"
  },
  LoadingTips_17478_LoadingTips = {
    Text = "Los miembros de la asociación de escultores a veces se autodenominan \"Pigmalión\" y su símbolo es un cuchillo de talla"
  },
  LoadingTips_17479_LoadingTips = {
    Text = "La disolución no es reconocida por el mundo, pero en algunas sociedades secretas, la gente cree firmemente que la disolución no es un desastre, sino una bendición de los dioses"
  },
  LoadingTips_17480_LoadingTips = {
    Text = "Con un diámetro de más de 5 metros, y todavía con posibilidad de expandirse, la gran d-marca se llama grieta de disolución.\nEl núcleo de la grieta se llama \"calamidad\""
  },
  LoadingTips_17481_LoadingTips = {
    Text = "El conocimiento de emergencia actúa directamente sobre la mente del despertado, estimulando su potencial y restaurando su estado al instante. El único inconveniente es su alto costo"
  },
  LoadingTips_17482_LoadingTips = {
    Text = "Las misiones de campo son rápidas y cambiantes, con un alto grado de imprevisibilidad.\nPara esta situación, la universidad de Mitag ha proporcionado dispositivos de emergencia a los miembros de campo para garantizar su seguridad en la máxima medida posible"
  },
  LoadingTips_17483_LoadingTips = {
    Text = "Los investigadores y guardianes rara vez investigan eventos de la realidad ordinaria, sino eventos especiales relacionados con disolución, cuerpo disuelto y otros relacionados con la dimensión espiritual"
  },
  LoadingTips_17484_LoadingTips = {
    Text = "En áreas con fenómenos de disolución, las proyecciones de la dimensión espiritual son más claras, y los dominios son más fáciles de observar, pero también son más cambiantes y peligrosos"
  },
  LoadingTips_17485_LoadingTips = {
    Text = "Según sus características, los Despertados se dividen en cuatro dominios: Profundidades, Carne, Dimensional y Caos"
  },
  LoadingTips_17486_LoadingTips = {
    Text = "Después de la ceremonia de la tumba de llaves, los investigadores y los guardianes deben realizar una misión supervisada por un instructor con el despiadador que emparejan, para asegurar que tienen la capacidad de llevar a cabo misiones independiente en el futuro"
  },
  LoadingTips_17487_LoadingTips = {
    Text = "La Comisión de Revisión del Tratado de Mystia (CMT por sus siglas) es una organización secreta formada por humanos comunes, creada conjuntamente por los gobiernos de varios países pero independiente de ellos.\nEs el primer descubridor y primer respondedor del d-fenómeno,\nademás de ser la primera línea de defensa de los humanos contra la disolución"
  },
  LoadingTips_17488_LoadingTips = {
    Text = "Los diferentes Despertados en el mismo dominio pueden cooperar mejor entre sí, pero puede haber cierta repulsión entre diferentes dominios.\nSolo el dominio del Caos no presenta este fenómeno"
  },
  LoadingTips_17489_LoadingTips = {
    Text = "El núcleo de plata existe generalmente en dos formas en el mundo real: líquido de núcleo de plata y núcleo de plata en forma de cubo romboédrico"
  },
  LoadingTips_17490_LoadingTips = {
    Text = "El índice gnóstico es el valor que mide la estabilidad de los fragmentos espirituales en la plata. \nCuanto más alto sea el índice de un despertador, menor será la posibilidad de perder el control y también habrá menos víctimas en caso de que esto ocurra"
  },
  LoadingTips_17491_LoadingTips = {
    Text = "Crear una llave de plata requiere un proceso complejo y se le graba un número único.\nProhibido comerciar o regalar la llave de plata. Si no tiene dueño, será recuperada por Missaga"
  },
  LoadingTips_17492_LoadingTips = {
    Text = "Los textos tabú están encerrados en la parte más alta de la estantería de la biblioteca, solo pueden ser consultados por quienes tienen permisos"
  },
  LoadingTips_17493_LoadingTips = {
    Text = "De acuerdo con los artículos relevantes del \"Tratado de Mystia\", la universidad de mitag proporcionará apoyo de tecnología de ficha de plata al comité del tratado de mystia para enfrentar la disolución y afrontar la crisis"
  },
  LoadingTips_17494_LoadingTips = {
    Text = "Cada individuo produce diferentes cantidades de Núcleo de Plata al disolverse.\nCuanto más fuerte es la mente del individuo, más Núcleo de Plata se produce al disolverse, y viceversa"
  },
  LoadingTips_17495_LoadingTips = {
    Text = "Los artículos representativos en la tecnología de núcleo de plata incluyen: dispositivo de observación de disolución, comunicador de la universidad de Mitag, llave de plata, etc. \nEl más especial y precioso es la llave de plata"
  },
  LoadingTips_17496_LoadingTips = {
    Text = "Durante la ceremonia de despertar, los investigadores y guardianes utilizarán la llave de plata para mejorar la conexión entre el núcleo de plata y la dimensión espiritual. \nUtilizando esta conexión, los investigadores y guardianes pueden capturar fragmentos espirituales que vagan en la dimensión espiritual y fijarlos dentro del núcleo de plata"
  },
  LoadingTips_17497_LoadingTips = {
    Text = "El despertador fue forzado a capturar y fijar fragmentos espirituales desde la dimensión espiritual mediante el núcleo de plata, y los fragmentos espirituales están influenciados por la dimensión espiritual. Por lo tanto, todos los despertadores, al ser despertados, se encuentran en un estado de locura natural, hasta que un investigador o guardián establezca una conexión con ellos"
  },
  LoadingTips_17498_LoadingTips = {
    Text = "La Universidad de Mitag, establecida el 16 de octubre del año 187 de Hongji, es una institución de educación superior dedicada a la investigación y combate contra la disolución"
  },
  LoadingTips_17499_LoadingTips = {
    Text = "La predecesora de la Universidad de Mitag, el Colegio de Mitag, fue fundado el 16 de octubre del año 90 de Hongji por Warde Phillips y otros dos cofundadores"
  },
  LoadingTips_17500_LoadingTips = {
    Text = "Los investigadores y guardianes que poseen una llave de plata pueden atravesar la niebla del patio escolar sin problemas, y entrar al campus junto a los despertadores enlazados"
  },
  LoadingTips_17501_LoadingTips = {
    Text = "Hace 315 años, una gran catástrofe arrasó el mundo.\nLa gente tomó ese año como el año cero, comenzando una nueva era: la era del Diluvio"
  },
  LoadingTips_17502_LoadingTips = {
    Text = "\"Que la llave de plata guíe el camino.\"\nEs el saludo común entre los miembros de la Universidad de Mitag, que encierra la fe inquebrantable de los mitaguenses"
  },
  LoadingTips_17503_LoadingTips = {
    Text = "\"Juro atravesar la oscuridad con la hoja de mi espada.\"\n Este es un saludo común entre los miembros del comité del tratado de mystia, que expresa la firme determinación de los miembros del comité en su lucha contra la disolución"
  },
  LoadingTips_17504_LoadingTips = {
    Text = "Los talentos especiales que tienen más habilidades que un investigador promedio y pueden enlazar más despertadores recibirán el título de guardián.\nHasta ahora, son muy pocos quienes pueden caminar por este mundo bajo el nombre de guardián"
  },
  LoadingTips_17505_LoadingTips = {
    Text = "En general, un investigador solo puede conectar a un despertador a la vez. Pero no se excluyen casos especiales"
  },
  LoadingTips_17506_LoadingTips = {
    Text = "Cuando no hay misiones de campo, los investigadores, guardianes y sus despertadores descansan en la universidad de mitag.\nTodos necesitan asistir a clases, participar en exámenes y completar largas tareas extraclase"
  },
  LoadingTips_17507_LoadingTips = {
    Text = "Todos los Despertados deben cumplir con las regulaciones del \"Acuerdo de Mystia\" y registrarse después de despertar"
  },
  LoadingTips_17508_LoadingTips = {
    Text = "En términos estrictos, los despertadores son también una forma de tecnología de ficha de plata"
  },
  LoadingTips_36756_LoadingTips = {
    Text = "Dependiendo del tipo de fisura, una fisura puede tener uno o más núcleos conocidos como \"Desastre\"."
  },
  LoadingTips_36757_LoadingTips = {
    Text = "Missaga desarrolló, perfeccionó y personalizó una serie de procesos de selección basados en la teoría de \"Composición mental y potencial de los investigadores\" para descubrir posibles investigadores sin alarmar al público"
  },
  LoadingTips_36758_LoadingTips = {
    Text = "Cada persona tiene un espíritu diferente, y las habilidades especiales de cada Guardián del Secreto también varían.\nLas habilidades conocidas incluyen: compartir recuerdos, compartir emociones, percibir sentimientos, etc"
  },
  LoadingTips_36759_LoadingTips = {
    Text = "Hace 315 años, una gran inundación arrasó el mundo. El orden colapsó, las ciudades se derrumbaron, y las montañas submarinas se elevaron, formando nuevas tierras"
  },
  LoadingTips_36760_LoadingTips = {
    Text = "El Leo, moneda de curso común del reino de Leo. También circulan monedas secundarias, predominantemente de melena y pensh. 1 Leo equivale a 10 melena, 1 melena equivale a 10 pensh"
  },
  LoadingTips_36761_LoadingTips = {
    Text = "Un espacio especial temporalmente independiente, sin influencia de otras mentes ni del mundo real, creado con la ayuda de instrumentos y núcleos de plata, se llama Dominio Artificial (Artificial Domain)"
  },
  LoadingTips_36762_LoadingTips = {
    Text = "A través del ascensor, se puede llegar al espacio subterráneo de mitag. \nAdemás de la mayor grieta L-01 de Londinium,\"charca negra\", aquí hay varias áreas restringidas que requieren cierto nivel de seguridad para ser ingresadas"
  },
  LoadingTips_36763_LoadingTips = {
    Text = "Debido a una cierta conexión entre la llave de plata y la dimensión espiritual, la llave de plata puede generar reacciones especiales cuando se acerca a individuos con anomalías espirituales"
  },
  LoadingTips_36764_LoadingTips = {
    Text = "El pacto es un conjunto de runas místicas registradas en materiales con núcleo de plata mediante métodos especiales.\nDiferentes pactos ofrecen diferentes ayudas, y una serie de pactos puede proporcionar más ayuda"
  },
  LoadingTips_36765_LoadingTips = {
    Text = "La baba de disolución es una sustancia negra viscosa que overflow de la marca de disolución.\nY al igual que el fenómeno de disolución en sí, sin instrumentos especiales, las personas comunes no pueden observarla directamente"
  },
  LoadingTips_36766_LoadingTips = {
    Text = "Un polvo negro que se transforma en algunos cuerpos disueltos tras su muerte, conocido como d-polvo"
  },
  LoadingTips_36767_LoadingTips = {
    Text = "El reino de Leo se ubica al este del océano atlántico, limitando con la federación constante y la unión siempreverde.\nSu área no es grande, pero su poder nacional es fuerte, siendo uno de los primeros países en reconstruirse después de la inundación"
  },
  LoadingTips_36768_LoadingTips = {
    Text = "La república de aglo está situada al oeste del océano atlántico, rodeada por mar, con un vasto territorio.\nLa república de aglo tiene una industria y una finanza muy desarrolladas, y su ciudad financiera, flecher, es un lugar de prosperidad al que aspiran muchos"
  },
  LoadingTips_36769_LoadingTips = {
    Text = "En el dominio, emociones, pensamientos, razonamientos y fijaciones pueden tener proyecciones observables.  \nEstas proyecciones generalmente no son tocables, o se desvanecen al primer contacto, engañando los sentidos de los individuos de la dimensión real"
  },
  LoadingTips_36770_LoadingTips = {
    Text = "La federación constante está ubicada en la laurasia oriental, y es una federación formada por varios pequeños países. Dentro de la federación, el arte es la búsqueda común de todos"
  },
  LoadingTips_36771_LoadingTips = {
    Text = "Proyecciones especiales pueden ser capturadas por el transferidor de gnosis y adherirse a la carta de comando, permitiendo que el despertador obtenga mejoras. Estas proyecciones se llaman plegarias (Orison)"
  },
  LoadingTips_36772_LoadingTips = {
    Text = "Según el tamaño de las grietas de disolución, se pueden dividir en 6 categorías: C, B, A, S, SS, SSS"
  },
  LoadingTips_36773_LoadingTips = {
    Text = "La asociación de escultores, una organización extrema inmersa en experimentos humanos malvados, fue fundada por el traidor de Mitag, Robert Rosenthal"
  },
  LoadingTips_36774_LoadingTips = {
    Text = "Los marineros, una antigua organización religiosa encabezada por Miria.\nTrabajan arduamente solo para resucitar a su único dios rey"
  },
  LoadingTips_36775_LoadingTips = {
    Text = "Los diferentes dominios en investigación permiten recolectar distintas cosas, incluso si parecen idénticas, pueden tener esencias muy diferentes"
  },
  LoadingTips_36776_LoadingTips = {
    Text = "El dominio es una dimensión especial entre la dimensión espiritual y la dimensión real, el espacio más cercano a la dimensión espiritual al cual los humanos pueden ingresar con su cuerpo"
  },
  LoadingTips_36777_LoadingTips = {
    Text = "La Universidad de Mitag es un tercero completamente neutral. Todos los asuntos dentro de la universidad son decididos en conjunto por el rector y los diversos gestores, sin estar sujetos a ninguna organización"
  },
  LoadingTips_36778_LoadingTips = {
    Text = "La existencia de la grieta de disolución no necesita depender de objetos físicos, el cielo, el mar, etc., son lugares donde puede aparecer la grieta de disolución"
  },
  LoadingTips_36779_LoadingTips = {
    Text = "La iglesia de la luz del templo, una organización religiosa secreta y maligna. Parece estar estrechamente relacionada con los escultores y los marineros"
  },
  LoadingTips_36780_LoadingTips = {
    Text = "La Comisión de Revisión del Tratado de Mystia es una organización muy grande.\nAdemás del Reino de Leo, tiene sucursales en la República de Aglo, la Federación Constante e incluso en el Imperio Lemhuashi"
  }
})
return Text_LoadingTips
