using UnityEngine;

public class DBOOHNKJMPC
{
	protected GameObject JMCGODCBNPF;

	protected Transform ODOADBIHDBI;

	public GameObject FPKFHKJEMGI => JMCGODCBNPF;

	public Transform GLBFMEOGCKC => ODOADBIHDBI;

	public virtual void CHLINNNHAOE()
	{
	}

	public virtual void GCOIBHGFMOC()
	{
	}

	protected Transform IMOHIMDOJBG(string IFJJCFMFHBH)
	{
		return JMCGODCBNPF.transform.Find(IFJJCFMFHBH);
	}

	public virtual void BECGLGNGOJH()
	{
	}

	protected GameObject OEGCDCABGNA(string IFJJCFMFHBH)
	{
		return JMCGODCBNPF.transform.Find(IFJJCFMFHBH).gameObject;
	}

	public DBOOHNKJMPC(GameObject MLJDJMHELDN)
	{
		JMCGODCBNPF = MLJDJMHELDN;
		ODOADBIHDBI = FPKFHKJEMGI.transform;
		BECGLGNGOJH();
	}

	protected T HFDJAMHIMAA<T>(string IFJJCFMFHBH = "") where T : Component
	{
		if (IFJJCFMFHBH == string.Empty || IFJJCFMFHBH == null || IFJJCFMFHBH == "")
		{
			return FPKFHKJEMGI.GetComponent<T>();
		}
		Transform transform = null;
		transform = JMCGODCBNPF.transform.Find(IFJJCFMFHBH);
		if (transform != null)
		{
			return transform.GetComponent<T>();
		}
		Debug.LogError("无效UI路径 ： " + IFJJCFMFHBH);
		return null;
	}
}
