public class ECIOBACCPPN : global::OPNHILNJIEI<CDOHDLHOLBL>
{
	private int MLDJIDOEBAO;

	protected override void CPBMNOHGBKN()
	{
	}

	protected override void HPEMFOAJBLD()
	{
		MLDJIDOEBAO++;
		if (GFKBKBMMPCO.LFCDCINBILJ == null || GFKBKBMMPCO.LFCDCINBILJ())
		{
			MHIOJJOMPLN();
		}
		else if (MLDJIDOEBAO >= GFKBKBMMPCO.MHPKIPIJHBE)
		{
			NKPCJIMOOLG.NHADPLDNKPF($"[ActionWaitCondition] 等待超时({GFKBKBMMPCO.MHPKIPIJHBE}帧), 强制结束。");
			GFKBKBMMPCO.KKBFJJFBNAC?.Invoke();
			MHIOJJOMPLN();
		}
	}

	protected override void HEDCNIKFCDC()
	{
		MLDJIDOEBAO = 0;
	}
}
