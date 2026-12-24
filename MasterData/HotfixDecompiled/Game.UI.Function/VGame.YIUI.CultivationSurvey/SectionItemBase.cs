namespace VGame.YIUI.CultivationSurvey
{
	public abstract class SectionItemBase : BaseComponent
	{
		public const string PkgName = "CultivationSurvey";

		public const string ResName = "SectionItem";

		public const string ResLoadPath = "VGameUI/CultivationSurvey/Prefabs/DependentRes/SectionItem.prefab";

		public RectTransform u_ComEndRectTransform { get; private set; }

		public RectTransform u_ComCompletedRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((UIBase)(this)).ComponentTable) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((SectionItemBase)(this)).u_ComEndRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEndRectTransform")));
					((SectionItemBase)(this)).u_ComCompletedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCompletedRectTransform")));
					return;
				}
				num = 0;
			}
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
