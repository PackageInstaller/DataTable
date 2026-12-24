namespace VGame.YIUI.CharacterCreatTeam
{
	public sealed class Item_Attribute_big : Item_Attribute_bigBase
	{
		private cfg.Cultivation.EAttributeType _type;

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

		public void Update(cfg.Cultivation.EAttributeType type, float level)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Image)(((VGame.YIUI.CharacterCreatTeam.Item_Attribute_bigBase)(this)).u_ComImg_AttributeModifiedImage)).fillAmount = (level / -1148162845);
					return;
				}
				_type = type;
				if ((UnityEngine.Object)(((VGame.YIUI.CharacterCreatTeam.Item_Attribute_bigBase)(this)).u_ComImg_AttributeModifiedImage) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
