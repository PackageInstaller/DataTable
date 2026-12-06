using System;
using CommonFrameWork;
using UnityEngine;

public class EEFDJKFCOKH : ENLECDIFGMJ
{
	private CMDBCCHBLFP GJKAKFHGPHO;

	public EEFDJKFCOKH(CMDBCCHBLFP POIDFKAALNA)
	{
		GJKAKFHGPHO = POIDFKAALNA;
	}

	protected override void NCKDOOGFGHJ()
	{
		int num;
		switch (GJKAKFHGPHO.BMNIEEOHEIA)
		{
		case CMDBCCHBLFP.MMKODLMOEAC.MultiPartRole:
			num = GJKAKFHGPHO.JLHMKBPLDGB.JEIHABHDHOH.EMELMHEJHPF.FDGBMNHFJAL;
			DPHOHICLECI(Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.LJCNGEGLPNH(num, NFDBDJACECC, null));
			break;
		case CMDBCCHBLFP.MMKODLMOEAC.NpcFigureRole:
			num = GJKAKFHGPHO.NCHPJCAHFPK.JEIHABHDHOH.EMELMHEJHPF.FDGBMNHFJAL;
			DPHOHICLECI(Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.CMMPGMKFJKM(num, NFDBDJACECC, null));
			break;
		default:
			throw new NotImplementedException();
		}
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableDirectorLog))
		{
			AHIHNDPHAFC.ONGEBMFMDIK.BNPBOAHPEJA(false, "[BattleDirector] {0} Start stcID = {1} frameCount = {2}", GetType(), num, Time.frameCount);
		}
	}
}
