using UnityEngine;

public class PHAPOMIKDLI : global::OPNHILNJIEI<OODNLMBLEAD>
{
	private float OBDIIFJCPJB;

	protected override void HPEMFOAJBLD()
	{
		base.HPEMFOAJBLD();
		OBDIIFJCPJB += Time.deltaTime;
		if (OBDIIFJCPJB >= GFKBKBMMPCO.MKLGCENPBKL)
		{
			MHIOJJOMPLN();
		}
	}

	protected override void HEDCNIKFCDC()
	{
		OBDIIFJCPJB = 0f;
	}

	protected override void CPBMNOHGBKN()
	{
		GFKBKBMMPCO.KCBLHDCPMJG?.Invoke();
	}
}
