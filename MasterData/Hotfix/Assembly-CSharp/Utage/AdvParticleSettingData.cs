using System.Runtime.CompilerServices;

namespace Utage;

public class AdvParticleSettingData : AdvSettingDictinoayItemBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass4_0
	{
		public AdvParticleSettingData _003C_003E4__this;

		public AdvSettingDataManager dataManager;

		public _003C_003Ec__DisplayClass4_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal string _003CBootInit_003Eb__0(string fileName, string fileType)
		{
			return _003C_003E4__this.FileNameToPath(fileName, fileType, dataManager.BootSetting);
		}
	}

	private AdvGraphicInfo graphic;

	public AdvGraphicInfo Graphic => graphic;

	public override bool InitFromStringGridRow(StringGridRow row)
	{
		if (row.IsEmptyOrCommantOut)
		{
			return false;
		}
		RowData = row;
		string value = AdvParser.ParseCell<string>(row, AdvColumnName.Label);
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		InitKey(value);
		graphic = new AdvGraphicInfo("Particle", 0, value, row, this);
		return true;
	}

	public void BootInit(AdvSettingDataManager dataManager)
	{
		_003C_003Ec__DisplayClass4_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass4_0();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.dataManager = dataManager;
		Graphic.BootInit((string fileName, string fileType) => CS_0024_003C_003E8__locals5._003C_003E4__this.FileNameToPath(fileName, fileType, CS_0024_003C_003E8__locals5.dataManager.BootSetting), CS_0024_003C_003E8__locals5.dataManager);
	}

	private string FileNameToPath(string fileName, string fileType, AdvBootSetting settingData)
	{
		return settingData.ParticleDirInfo.FileNameToPath(fileName);
	}
}
