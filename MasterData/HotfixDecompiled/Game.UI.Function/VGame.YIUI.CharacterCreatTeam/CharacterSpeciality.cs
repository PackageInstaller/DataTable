namespace VGame.YIUI.CharacterCreatTeam
{
	public sealed class CharacterSpeciality : CharacterSpecialityBase
	{
		private cfg.Cultivation.ESpecialityType _type;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void Update(cfg.Cultivation.ESpecialityType type, int level)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					_type = type;
					if ((UnityEngine.Object)(((CharacterSpecialityBase)(this)).u_ComText_LevelTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((TMP_Text)(((CharacterSpecialityBase)(this)).u_ComText_LevelTextMeshProUGUI)).text = (string)(level.ToString());
					return;
				}
				num = 1;
			}
		}
	}
}
