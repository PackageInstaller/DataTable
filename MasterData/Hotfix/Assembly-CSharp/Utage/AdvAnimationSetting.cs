using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Utage;

public class AdvAnimationSetting : AdvSettingBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass2_0
	{
		public string name;

		public _003C_003Ec__DisplayClass2_0()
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

		internal bool _003CFind_003Eb__0(AdvAnimationData x)
		{
			return x.Clip.name == name;
		}
	}

	private List<AdvAnimationData> DataList = new List<AdvAnimationData>();

	protected override void OnParseGrid(StringGrid grid)
	{
		int index = 0;
		while (index < grid.Rows.Count)
		{
			if (grid.Rows.get_Item(index).IsEmpty)
			{
				index++;
				continue;
			}
			AdvAnimationData item = new AdvAnimationData(grid, ref index, legacy: true);
			DataList.Add(item);
		}
	}

	public AdvAnimationData Find(string name)
	{
		_003C_003Ec__DisplayClass2_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass2_0();
		CS_0024_003C_003E8__locals2.name = name;
		return DataList.Find((AdvAnimationData x) => x.Clip.name == CS_0024_003C_003E8__locals2.name);
	}
}
