using System;
using System.Threading.Tasks;
using CommonFrameWork;

public abstract class FMJFPGHPHGL<T, MsgID> : TaskCompletionSource<(T, ADACNNHIHMJ)>
{
	private MsgID JLPJEIKAPBO;

	private AJKNCHEJGEA ILBNNHMLDAB;

	private float CBJMBGJMGIC = 5f;

	protected abstract Action<MsgID, Action<T>> DPAMEBHAGGO { get; }

	protected abstract Action<MsgID, Action<T>> CJNPPIHCOJN { get; }

	private void GGBAEPMBPOH(MsgID KCLMEGHNBAH)
	{
		CJNPPIHCOJN?.Invoke(KCLMEGHNBAH, MPNPPIOIKNI);
	}

	private void MPNPPIOIKNI(T DCAPJGFNDFA)
	{
		ENPGCOLHLNF(DCAPJGFNDFA, ADACNNHIHMJ.Success);
	}

	private void CMHOFBFGILH(object IMBDBDFDNLH)
	{
		ENPGCOLHLNF(default, ADACNNHIHMJ.TimeOut);
	}

	public Task<(T, ADACNNHIHMJ)> MOBAJJAEEKK()
	{
		ILBNNHMLDAB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(CBJMBGJMGIC, CMHOFBFGILH);
		LAJFHCIHOJL(JLPJEIKAPBO);
		return Task;
	}

	public void ENPGCOLHLNF(T DMLAAAJAFLL, ADACNNHIHMJ PLDNADKNAIA)
	{
		ILBNNHMLDAB?.OFCHJEBIIKP();
		GGBAEPMBPOH(JLPJEIKAPBO);
		SetResult((DMLAAAJAFLL, PLDNADKNAIA));
	}

	private void LAJFHCIHOJL(MsgID KCLMEGHNBAH)
	{
		DPAMEBHAGGO?.Invoke(KCLMEGHNBAH, MPNPPIOIKNI);
	}

	public FMJFPGHPHGL(MsgID JLPJEIKAPBO, float CBJMBGJMGIC = 5f)
	{
		this.JLPJEIKAPBO = JLPJEIKAPBO;
		this.CBJMBGJMGIC = CBJMBGJMGIC;
	}
}
