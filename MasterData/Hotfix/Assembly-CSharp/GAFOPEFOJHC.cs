using System.Runtime.CompilerServices;
using System.Text;

public class GAFOPEFOJHC
{
	private uint AGDDCKPNJJO;

	private uint EGIDPOKNAIK;

	[CompilerGenerated]
	private bool CENCDOHLAGI__BackingField;

	public bool JGJEPJHLAPF;

	public bool HEBCDIMGLLG
	{
		[CompilerGenerated]
		get
		{
			return CENCDOHLAGI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CENCDOHLAGI__BackingField = value;
		}
	}

	public GAFOPEFOJHC(uint DDHOEADNCLF)
	{
		AGDDCKPNJJO = DDHOEADNCLF;
		StringBuilder stringBuilder = new StringBuilder(DDHOEADNCLF + "001");
		EGIDPOKNAIK = uint.Parse(stringBuilder.ToString());
	}

	public ABLIPPCGLLA HGIFPOPNJNF()
	{
		if (JGJEPJHLAPF)
		{
			HEBCDIMGLLG = true;
			return null;
		}
		ABLIPPCGLLA dataById = LKPKEOCIFAI.KEFPDPGDGBO.GetDataById(EGIDPOKNAIK);
		if (dataById.MAFCOOCCNNC == 1)
		{
			JGJEPJHLAPF = true;
			return dataById;
		}
		EGIDPOKNAIK++;
		return dataById;
	}
}
