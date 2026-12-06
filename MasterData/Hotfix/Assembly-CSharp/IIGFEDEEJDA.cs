using UnityEngine;

public abstract class IIGFEDEEJDA
{
	protected GameObject JPBINDCFGPI;

	protected abstract void MIBADDELPJD();

	public virtual void FJCKNDEFDKB(ABLIPPCGLLA CGLMHDBLEKB)
	{
		JPBINDCFGPI.SetActive(value: true);
	}

	public virtual void LPGHBBNLIFA()
	{
		MIBADDELPJD();
		JPBINDCFGPI.SetActive(value: false);
	}

	public virtual void ENGADFKMDHK()
	{
		JPBINDCFGPI.SetActive(value: false);
	}

	public IIGFEDEEJDA(GameObject IIHMKDNGOAA)
	{
		if (IIHMKDNGOAA == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC("GO为空，无法初始化 战斗演出中对话面板的普通对话 的UI控制");
		}
		else
		{
			JPBINDCFGPI = IIHMKDNGOAA;
		}
	}
}
