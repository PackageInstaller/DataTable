namespace VGame.YIUI.Settings
{
	public sealed class SettingsViewItem : SettingsViewItemBase
	{
		private CClientSetting settingData;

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

		public void SetData(CClientSetting data)
		{
			settingData = data;
			((TMP_Text)(((SettingsViewItemBase)(this)).u_ComTxt_InfoTextMeshProUGUI)).text = (string)(((CClientSetting)(data)).SettingName);
			((ViewBtnItem)(((SettingsViewItemBase)(this)).u_UISlot_ViewBtn)).SetData((CClientSetting)(data));
		}
	}
}
