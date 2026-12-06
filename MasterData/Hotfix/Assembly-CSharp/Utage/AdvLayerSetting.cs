using System.Runtime.CompilerServices;

namespace Utage;

public class AdvLayerSetting : AdvSettingDataDictinoayBase<AdvLayerSettingData>
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public AdvLayerSettingData.LayerType type;

		public _003C_003Ec__DisplayClass1_0()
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

		internal bool _003CInitDefault_003Eb__0(AdvLayerSettingData item)
		{
			return item.Type == type;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass4_0
	{
		public AdvLayerSettingData.LayerType type;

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

		internal bool _003CFindDefaultLayer_003Eb__0(AdvLayerSettingData item)
		{
			if (item.Type == type)
			{
				return item.IsDefault;
			}
			return false;
		}
	}

	public override void ParseGrid(StringGrid grid)
	{
		base.ParseGrid(grid);
		InitDefault(AdvLayerSettingData.LayerType.Bg, 0);
		InitDefault(AdvLayerSettingData.LayerType.Character, 100);
		InitDefault(AdvLayerSettingData.LayerType.Sprite, 200);
	}

	private void InitDefault(AdvLayerSettingData.LayerType type, int defaultOrder)
	{
		_003C_003Ec__DisplayClass1_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass1_0();
		CS_0024_003C_003E8__locals4.type = type;
		AdvLayerSettingData advLayerSettingData = List.Find((AdvLayerSettingData item) => item.Type == CS_0024_003C_003E8__locals4.type);
		if (advLayerSettingData == null)
		{
			advLayerSettingData = new AdvLayerSettingData();
			advLayerSettingData.InitDefault(CS_0024_003C_003E8__locals4.type.ToString() + " Default", CS_0024_003C_003E8__locals4.type, defaultOrder);
			AddData(advLayerSettingData);
		}
		advLayerSettingData.IsDefault = true;
	}

	public bool Contains(string layerName, AdvLayerSettingData.LayerType type)
	{
		if (Dictionary.TryGetValue(layerName, out var value))
		{
			if (value.Type != type)
			{
				return value.Type == AdvLayerSettingData.LayerType.Dummy;
			}
			return true;
		}
		return false;
	}

	public bool Contains(string layerName)
	{
		return Dictionary.ContainsKey(layerName);
	}

	public AdvLayerSettingData FindDefaultLayer(AdvLayerSettingData.LayerType type)
	{
		_003C_003Ec__DisplayClass4_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass4_0();
		CS_0024_003C_003E8__locals2.type = type;
		return List.Find((AdvLayerSettingData item) => item.Type == CS_0024_003C_003E8__locals2.type && item.IsDefault);
	}
}
