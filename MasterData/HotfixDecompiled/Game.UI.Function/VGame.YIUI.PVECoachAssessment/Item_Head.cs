namespace VGame.YIUI.PVECoachAssessment
{
	public sealed class Item_Head : Item_HeadBase
	{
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

		public void SetData(int index, int ip)
		{
			int num = 0;
			CCharacter cCharacter = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ETTask)(((Image)(((Item_HeadBase)(this)).u_ComImage_1Image)).SetImageSpriteByIconStr((string)(((CCharacter)(cCharacter)).Icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
					return;
				}
				((UIStateBinder)(((Item_HeadBase)(this)).u_ComNumUIStateBinder)).ApplyState((index));
				cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCCharacters().Find((CCharacter c) => ((CCharacter)(c)).IpId == (cfg.ip_character.IPCharacterEnum)ip);
				if (cCharacter != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void SetState(bool isNone)
		{
			((GameObject)(((UnityEngine.Component)(((Item_HeadBase)(this)).u_ComNoneRectTransform)).gameObject)).SetActive(((((isNone ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((Item_HeadBase)(this)).u_ComNomalRectTransform)).gameObject)).SetActive(((isNone ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
