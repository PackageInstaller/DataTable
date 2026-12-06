using CommonFrameWork;
using Google.Protobuf.Collections;
using ProtoCsmsg;
using UnityEngine;

public class FHGGJCMAKPP : NPJHBDMNFLC
{
	private uint DIDIFDBHEOC;

	private RepeatedField<uint> CKEFLOLCMKN;

	private uint GNMEAMLADBP;

	private bool KENDHBLOKBB;

	public RepeatedField<uint> MNLOBDNHMLN => CKEFLOLCMKN;

	public uint JFHENJJPPGE => DIDIFDBHEOC;

	protected override void IHNICLNKPGL()
	{
		StageOther stageOther = new StageOther();
		LMEJAOKABPF lMEJAOKABPF = new LMEJAOKABPF();
		lMEJAOKABPF.LMCKFHOGJDO = Singleton<LMKIDGKIIJK>.Instance.HBMKKOPEIJP();
		uint num = 0u;
		for (int i = 0; i < CKEFLOLCMKN.Count; i++)
		{
			lMEJAOKABPF.FLAMOBEPOGN.Add(CKEFLOLCMKN[i]);
			MBDIDLLOBNH dataById = LKPKEOCIFAI.JGKICHOOLLD.GetDataById(CKEFLOLCMKN[i]);
			num += dataById.CBLHHMLLKCE;
		}
		lMEJAOKABPF.PHFCPKNENHD = DIDIFDBHEOC;
		lMEJAOKABPF.BMEIDPOBFAE = num;
		stageOther.MythicHard = lMEJAOKABPF;
		Singleton<MFLIDGNAOFD>.Instance.CIPPLHGGIMD(PLIAKPIMEOB.IHCHOJFOAAJ, KENDHBLOKBB, stageOther);
	}

	public FHGGJCMAKPP(Camera NKAPEHMHMDB, HNOIJIAPLAD DMLAAAJAFLL, OEOEHHODOMN IAFDJEGAPCB)
		: base(NKAPEHMHMDB, DMLAAAJAFLL, IAFDJEGAPCB)
	{
		DIDIFDBHEOC = IAFDJEGAPCB.CBPPBBIJIFP<uint>("ExpandMissionID");
		CKEFLOLCMKN = IAFDJEGAPCB.CBPPBBIJIFP<RepeatedField<uint>>("ExpandMissionBuffIDs");
		KENDHBLOKBB = IAFDJEGAPCB.CBPPBBIJIFP<bool>("TestMode");
		GNMEAMLADBP = DMLAAAJAFLL.BJHIGAPDGBP;
	}
}
