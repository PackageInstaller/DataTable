using UnityEngine;
using Utage;

[AddComponentMenu("Utage/TemplateUI/UtageUguiTitle")]
public class UtageUguiTitle : UguiView
{
	[SerializeField]
	protected AdvEngineStarter starter;

	public UtageUguiMainGame mainGame;

	public UtageUguiConfig config;

	public UtageUguiSaveLoad load;

	public UtageUguiGallery gallery;

	public UtageUguiLoadWait download;

	public GameObject downloadButton;

	public AdvEngineStarter GFNJKEABLFD => LHNGKALMHLN.ENMIJANAJOB(this, ref starter);

	public virtual void IIFDNKLBLIN()
	{
		Close();
		gallery.Open(this);
	}

	public virtual void JFACJKIKHPA(string NKBLLIDEIHL)
	{
		Close();
		mainGame.LLNDGBKLPKA(NKBLLIDEIHL);
	}

	public virtual void ONPEDPMPGKL()
	{
		Close();
		config.Open(this);
	}

	public virtual void JGFLEDOMOEN()
	{
		Close();
		download.Open(this);
	}

	public virtual void IBPCCNGLIAB()
	{
		Close();
		load.IKHOBEDPLAH(this);
	}

	protected virtual void EBEDBEBLEND()
	{
		if (downloadButton != null)
		{
			downloadButton.SetActive(value: false);
		}
	}

	public virtual void CNHNGMIJHHK()
	{
		Close();
		mainGame.MOIEFFDDDCD();
	}

	protected virtual void LDKHHAEGFBK(string JDBLNGFGBBA)
	{
		download.onClose.RemoveAllListeners();
		Close();
		mainGame.LLNDGBKLPKA(JDBLNGFGBBA);
	}

	public UtageUguiTitle()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (float)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
