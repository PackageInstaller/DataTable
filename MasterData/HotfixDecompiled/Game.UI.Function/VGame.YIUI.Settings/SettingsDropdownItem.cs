namespace VGame.YIUI.Settings
{
	public sealed class SettingsDropdownItem : SettingsDropdownItemBase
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
			if (data != null)
			{
				switch (0)
				{
				}
				settingData = data;
				((TMP_Text)(((SettingsDropdownItemBase)(this)).u_ComTxt_InfoTextMeshProUGUI)).text = (string)(((CClientSetting)(data)).SettingName);
				((Item_DropdownMenu_dark)(((SettingsDropdownItemBase)(this)).u_UISlot_Dropdown)).SetData((CClientSetting)(data));
			}
		}
	}
}
