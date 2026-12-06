using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class GKNFKODCNAH : IPCDJEOIKLI
{
	private MNJIKGPPPCG PDMNPDPIOMF;

	[CompilerGenerated]
	private readonly DFEIFKEFNDM OJGKGALPMMC__BackingField;

	public override int AGHNAALGNHN => 1;

	public override bool CNLDHFJMBID => PDMNPDPIOMF.CNLDHFJMBID;

	public override DFEIFKEFNDM GEHJGFLHBMA
	{
		[CompilerGenerated]
		get
		{
			return OJGKGALPMMC__BackingField;
		}
	}

	public override int JBAADMBMJJE
	{
		get
		{
			return PDMNPDPIOMF?.JBAADMBMJJE ?? 0;
		}
		protected set
		{
			JBAADMBMJJE = value;
		}
	}

	public override IReadOnlyList<uint> JGJEOPLGMCP => PDMNPDPIOMF.JGJEOPLGMCP;

	public override uint BLPOIEEMNDJ()
	{
		return PDMNPDPIOMF?.PMOOCKOEDPL ?? 0;
	}

	public override IReadOnlyList<uint> FCOPDLPJDHK()
	{
		return PDMNPDPIOMF?.AGFJNGBDOJH;
	}

	public override int COCLHGNNFOK()
	{
		return PDMNPDPIOMF.JBAADMBMJJE;
	}

	public GKNFKODCNAH(MLGCBFDMNPA LBAGFFMFJLC, long IHCHOJFOAAJ, uint JCMPGFFGENB, FEEBKCEFLHH EIGDNKPHKAF, GJIINNKMKIG DMLAAAJAFLL)
		: base(LBAGFFMFJLC, IHCHOJFOAAJ, JCMPGFFGENB, EIGDNKPHKAF, DMLAAAJAFLL)
	{
		PDMNPDPIOMF = DMLAAAJAFLL.IJCAMLKGIBI;
		if (PDMNPDPIOMF == null)
		{
			Debug.LogError("错误的配置数据");
		}
		else
		{
			OJGKGALPMMC__BackingField = LKPKEOCIFAI.BIMJHECMPCA.GetDataById(PDMNPDPIOMF.KMNKMNIONNC);
		}
	}
}
