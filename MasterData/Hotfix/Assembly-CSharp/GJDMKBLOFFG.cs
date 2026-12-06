using UnityEngine.Rendering;

public class GJDMKBLOFFG
{
	private ObjectPool<ACMLKHCFCNF> JEKBCECGHJP;

	public void GCOIBHGFMOC(ACMLKHCFCNF FEEFMPNHIOM)
	{
		JEKBCECGHJP.Release(FEEFMPNHIOM);
	}

	public GJDMKBLOFFG()
	{
		JEKBCECGHJP = new ObjectPool<ACMLKHCFCNF>(AJDJGIBPJBJ, null);
	}

	public void BGEOHDGJPOC()
	{
		JEKBCECGHJP.Destroy();
	}

	public ACMLKHCFCNF GMBACJEEACH()
	{
		return JEKBCECGHJP.Get();
	}

	private void AJDJGIBPJBJ(ACMLKHCFCNF FFGMMGJLELC)
	{
	}
}
