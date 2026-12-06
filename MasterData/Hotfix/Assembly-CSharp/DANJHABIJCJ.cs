using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.FixedMath;
using GF2.Message;
using UnityEngine;

public class DANJHABIJCJ
{
	[CompilerGenerated]
	private fix64 IKEJJAEGGMI__BackingField = fix64.MEKONCAOKFG(1f);

	private int KELLFJGINLH;

	private int IGJEAGFNMHK;

	[CompilerGenerated]
	private float ALCHLEGDAHB__BackingField;

	public fix64 DHJPNEAFOLG
	{
		[CompilerGenerated]
		get
		{
			return IKEJJAEGGMI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IKEJJAEGGMI__BackingField = value;
		}
	}

	public float HOBGCEDDOFM
	{
		get
		{
			if (fix64.EADCAHOAADH(DHJPNEAFOLG, fix64.MEKONCAOKFG(0)))
			{
				return Time.unscaledTime - AOBEHBNJFHP;
			}
			return 0f;
		}
	}

	public float AOBEHBNJFHP
	{
		[CompilerGenerated]
		get
		{
			return ALCHLEGDAHB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ALCHLEGDAHB__BackingField = value;
		}
	}

	public void OCIDDLNBBJF(bool KCILNKKMMAA, MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO CLPIBAHMDDP)
	{
		if (KCILNKKMMAA)
		{
			IGJEAGFNMHK |= (int)CLPIBAHMDDP;
		}
		else
		{
			IGJEAGFNMHK &= (int)(~CLPIBAHMDDP);
		}
		ICGIBJMKKJL.JDBICMFCDPD("[DzTimeFlag]client TryRequireBulletTime time = {0} code = {1} tag = {2}", (!KCILNKKMMAA) ? 1 : 0, CLPIBAHMDDP, IGJEAGFNMHK);
	}

	public void NMNEMPODFOE(fix64 LMPKNNDBFFF, int LCHEENAAGGA)
	{
		if (!DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.ReadyDzMapServerReceive) && LCHEENAAGGA > 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC("严重错误在服务器 还没有 SC_DarkZoneRunning 消息之前 先收到玩家时停的逻辑");
		}
		ICGIBJMKKJL.JDBICMFCDPD("[DzTimeFlag]Set time scale = {0}, tag = {1}", LMPKNNDBFFF, LCHEENAAGGA);
		DHJPNEAFOLG = LMPKNNDBFFF;
		KELLFJGINLH = LCHEENAAGGA;
		AOBEHBNJFHP = (fix64.FNCJFNAMCBH(LMPKNNDBFFF, fix64.MEKONCAOKFG(0)) ? 0f : Time.unscaledTime);
		if (KELLFJGINLH > 0)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1000079u, null);
		}
	}
}
