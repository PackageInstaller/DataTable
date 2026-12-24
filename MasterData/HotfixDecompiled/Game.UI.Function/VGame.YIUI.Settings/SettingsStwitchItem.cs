namespace VGame.YIUI.Settings
{
	public sealed class SettingsStwitchItem : SettingsStwitchItemBase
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.Error((string)("[Settings] 开关子项缺失 param=" + ((CClientSetting)(data)).SettingParam));
					return;
				case 3:
					((TMP_Text)(((SettingsStwitchItemBase)(this)).u_ComTxt_InfoTextMeshProUGUI)).text = (string)(((CClientSetting)(data)).SettingName);
					num = ((((SettingsStwitchItemBase)(this)).u_UISlot_Switch == null) ? 2 : 1);
					continue;
				case 1:
					((SwitchBtnItem)(((SettingsStwitchItemBase)(this)).u_UISlot_Switch)).SetData((CClientSetting)(settingData));
					return;
				}
				settingData = data;
				if (data != null)
				{
					num = 3;
					continue;
				}
				return;
			}
		}
	}
}
