using System.Collections.Generic;
using System.Linq;
using Google.Protobuf.Collections;
using LogEngine;

public struct MLNLDKKCBGJ
{
	public uint OBABGIKACIM;

	public uint BPLPIFDAPIE;

	public uint JCBJDOENKDJ;

	public uint LHIPDFJONPK;

	public uint[] PJBBFJBCHIC;

	public uint CNIAKPFKFJF;

	public uint[] FBLDDIDCHFE;

	public uint NNFGAEPBBJK;

	public static MLNLDKKCBGJ KJBNPGBHPKG(uint DHIALHLNLFH, RepeatedField<uint> MJBCLIGOCKL, uint CNIAKPFKFJF = 0u, IEnumerable<uint> FBLDDIDCHFE = null, uint NNFGAEPBBJK = 0u, uint POAAHBLDCFP = 0u)
	{
		MLNLDKKCBGJ result = new MLNLDKKCBGJ
		{
			OBABGIKACIM = DHIALHLNLFH,
			PJBBFJBCHIC = new uint[MJBCLIGOCKL.Count]
		};
		for (int i = 0; i < MJBCLIGOCKL.Count; i++)
		{
			result.PJBBFJBCHIC[i] = MJBCLIGOCKL[i];
		}
		if (MJBCLIGOCKL.Count > 0)
		{
			result.LHIPDFJONPK = MJBCLIGOCKL[0];
		}
		else
		{
			LoggerHelper.Error($"DarKovMatchParam 队伍枪列表为空 mapId={DHIALHLNLFH} difficulty={CNIAKPFKFJF}");
		}
		result.CNIAKPFKFJF = CNIAKPFKFJF;
		result.FBLDDIDCHFE = FBLDDIDCHFE?.ToArray();
		result.NNFGAEPBBJK = NNFGAEPBBJK;
		result.JCBJDOENKDJ = POAAHBLDCFP;
		return result;
	}
}
