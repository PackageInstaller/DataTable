using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class EGNPDJBHIMP : IHAJHKNEJLN.GCEEOBPEALE
{
	[CompilerGenerated]
	private sealed class OHNIOLNBLPF
	{
		public HBNAENDIDKG modelConfig;

		public EGNPDJBHIMP _003C_003E4__this;

		public OHNIOLNBLPF()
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

		internal void FHNEBGJLKHM(FPMAOCPFJND result)
		{
			_003C_003E4__this.ICLLNKJOKEP--;
			if (!result.NKLKCJCOOIE)
			{
				ONKBFMIIJCA.LEIFMGONOBK(result.LJOKKHADJFE, result.GMBKEIFHFIC, modelConfig);
			}
		}
	}

	private int ICLLNKJOKEP;

	private List<IJPCGKFCJDE> NEEBPPIPBBP;

	protected override bool HPEMFOAJBLD()
	{
		if (NEEBPPIPBBP == null)
		{
			return false;
		}
		if (DOIAAKIFOEE.GNCOLGJOLCJ())
		{
			return true;
		}
		foreach (KeyValuePair<uint, ADOBEFHJIMB> item in LDAFGAOBKGP.ENFEEBLDNJG(NEEBPPIPBBP))
		{
			OHNIOLNBLPF CS_0024_003C_003E8__locals5 = new OHNIOLNBLPF();
			CS_0024_003C_003E8__locals5._003C_003E4__this = this;
			ADOBEFHJIMB value = item.Value;
			DMAIBPDOCDD.IDGNLGOPFCO.EJMLGJGJEKE(value.BEDLNMOFOIA, OLOEHHMJKBF.PoolStrategy_RoomClear, value);
			DMAIBPDOCDD.IDGNLGOPFCO.EJMLGJGJEKE(value.BEDLNMOFOIA, OLOEHHMJKBF.PoolStrategy_TimeRelease, value);
			CS_0024_003C_003E8__locals5.modelConfig = value.CINJEKNFILK;
			string bEDLNMOFOIA = value.BEDLNMOFOIA;
			int num = value.BLJIOGBOKNK;
			int num2 = 2;
			ICLLNKJOKEP += CGEMHMDNGBH.OLCCKIFEKOG(num2, num);
			DMAIBPDOCDD.IDGNLGOPFCO.IDJLLAONGIH(bEDLNMOFOIA, num, num2, (FPMAOCPFJND result) =>
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.ICLLNKJOKEP = CS_0024_003C_003E8__locals5._003C_003E4__this.ICLLNKJOKEP - 1;
				if (!result.NKLKCJCOOIE)
				{
					ONKBFMIIJCA.LEIFMGONOBK(result.LJOKKHADJFE, result.GMBKEIFHFIC, CS_0024_003C_003E8__locals5.modelConfig);
				}
			});
		}
		return true;
	}

	private void FGMGNIOFDKM(string GFNKLLBLKLK)
	{
	}

	protected override bool ICAOIJDCJDO()
	{
		return ICLLNKJOKEP <= 0;
	}

	protected override bool MLGPBBBLFPD()
	{
		return true;
	}

	public EGNPDJBHIMP(List<IJPCGKFCJDE> DMLAAAJAFLL)
	{
		JFOIFGNFLPH = "怪物预加载";
		NEEBPPIPBBP = DMLAAAJAFLL;
	}

	protected override void DJDADIAEJPF()
	{
		ICGIBJMKKJL.HCACLDKOOCC("预加载超时，剩余{0}个资源未完成加载", ICLLNKJOKEP);
	}
}
