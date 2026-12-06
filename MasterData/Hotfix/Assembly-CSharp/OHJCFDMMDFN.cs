using UnityEngine.Rendering;

public class OHJCFDMMDFN
{
	private ObjectPool<BAHDMNOPHGH> JEKBCECGHJP;

	public void GCOIBHGFMOC(BAHDMNOPHGH FEEFMPNHIOM)
	{
		JEKBCECGHJP.Release(FEEFMPNHIOM);
	}

	public OHJCFDMMDFN()
	{
		JEKBCECGHJP = new ObjectPool<BAHDMNOPHGH>(AJDJGIBPJBJ, null);
	}

	private void AJDJGIBPJBJ(BAHDMNOPHGH FFGMMGJLELC)
	{
	}

	public void BGEOHDGJPOC()
	{
		JEKBCECGHJP.Destroy();
	}

	public BAHDMNOPHGH GMBACJEEACH()
	{
		return JEKBCECGHJP.Get();
	}
}
