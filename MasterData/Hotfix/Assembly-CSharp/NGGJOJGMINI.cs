using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;

public class NGGJOJGMINI : CEKPEJLKAPF
{
	private AFNMFPNNDPL CHNGKACIFDD;

	private bool KNPLHFMFIAM;

	public void HELKFDBANBP(NHBONKELLDN OMHKNCEOJCI)
	{
		CHNGKACIFDD.HELKFDBANBP(OMHKNCEOJCI);
	}

	private bool FJFJGMJOODP()
	{
		if (KNPLHFMFIAM)
		{
			return true;
		}
		NHBONKELLDN nHBONKELLDN = Singleton<EJNANJKMKOA>.Instance.OBKBBIBOAAM();
		if (nHBONKELLDN != null)
		{
			IHILCNLFCGL iHILCNLFCGL = new IHILCNLFCGL();
			iHILCNLFCGL.AFOBPOGEHII = new List<NHBONKELLDN>
			{
				nHBONKELLDN,
				new PLCJACLMOMK
				{
					EPEJJECNEBJ = AICIKGOHGGL
				}
			};
			HELKFDBANBP(iHILCNLFCGL);
			KNPLHFMFIAM = true;
			return true;
		}
		return false;
	}

	protected override void FAGHHFMMNLH()
	{
		CHNGKACIFDD = new AFNMFPNNDPL();
		CHNGKACIFDD.LPGHBBNLIFA(DOOKDDOEPED, new FHKMEAKOLMH());
	}

	public override void Update(float PHLIBECGKMO)
	{
		bool flag = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL(DOOKDDOEPED.HFAKLOGEFPC) == DOOKDDOEPED;
		CHNGKACIFDD.Update(PHLIBECGKMO, !flag);
		if (CHNGKACIFDD.KELAGKMBLLE() && !FJFJGMJOODP())
		{
			GNCHLEMNCHM.LABAFKHCGAB<NGGJOJGMINI>();
		}
	}

	private void LONOFFBFNKD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		FJFJGMJOODP();
	}

	public override void GCOIBHGFMOC()
	{
		CHNGKACIFDD.GCOIBHGFMOC();
	}

	protected override void OALDFGABMCP()
	{
		DOOKDDOEPED.LINBAHCLCLD(POAAELKFHKN: true);
		FJFJGMJOODP();
		Singleton<MessageSystemEx>.Instance.AddListener(HEODNAMEOGK.OnGuildWarReceiverServerOperation, LONOFFBFNKD);
	}

	private void AICIKGOHGGL(LLLAEFENGBB NAPOICNDPCB)
	{
		KNPLHFMFIAM = false;
		Singleton<EJNANJKMKOA>.Instance.CCHMGFDIJPJ();
		FJFJGMJOODP();
	}

	public override void AJLIMIOCPGD()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(HEODNAMEOGK.OnGuildWarReceiverServerOperation, LONOFFBFNKD);
		DOOKDDOEPED.LINBAHCLCLD(POAAELKFHKN: false);
		Singleton<MessageSystemEx>.Instance.SendMessage(HEODNAMEOGK.OnGuildWarExploreWaitInput, null, null);
	}
}
