namespace VGame.YIUI.CultivationSchedule
{
	public abstract class CultivationPressureBase : BaseComponent
	{
		public enum Ecolor
		{
			green,
			yellow,
			red
		}

		public const string PkgName = "CultivationSchedule";

		public const string ResName = "CultivationPressure";

		public const string ResLoadPath = "VGameUI/CultivationSchedule/Prefabs/Items/CultivationPressure.prefab";

		public UIStateBinder u_ComCultivationPressureUIStateBinder { get; private set; }

		public Image u_ComPic_PrgValueImage { get; private set; }

		public Image u_ComIconImage { get; private set; }

		public TextMeshProUGUI u_ComText_OriginTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_ModifiedTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationPressureBase)(this)).u_ComCultivationPressureUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCultivationPressureUIStateBinder")));
			((CultivationPressureBase)(this)).u_ComPic_PrgValueImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_PrgValueImage")));
			((CultivationPressureBase)(this)).u_ComIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIconImage")));
			((CultivationPressureBase)(this)).u_ComText_OriginTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_OriginTextMeshProUGUI")));
			((CultivationPressureBase)(this)).u_ComText_ModifiedTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_ModifiedTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStatecolor(Ecolor stateEnum)
		{
			((UIStateBinder)(((CultivationPressureBase)(this)).u_ComCultivationPressureUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
