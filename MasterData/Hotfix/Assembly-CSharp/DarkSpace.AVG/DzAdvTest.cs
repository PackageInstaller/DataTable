using StaticTable;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DarkSpace.AVG;

public class DzAdvTest : MonoBehaviour
{
	public enum PAIMLFMLGHC
	{
		None,
		DzAdvData,
		SysAdvData
	}

	[SerializeField]
	public DzAdvUguiMessageWindowTMP testWindow;

	[SerializeField]
	public DzAdvUguiSelectionManager testSelectWindow;

	public static DzAdvTest Ins;

	private AKNEMKAJKAJ LIKHCJFIEKD;

	private MANAIJCFABP IDADMCFELPL;

	private PAIMLFMLGHC CBKPFODNJLH;

	public uint InputDialogID = 1001u;

	private void CAKGKFOELFG(PAIMLFMLGHC MKOGEDFAJDI)
	{
		bool flag = IDADMCFELPL == null;
		if (CBKPFODNJLH != MKOGEDFAJDI)
		{
			CBKPFODNJLH = MKOGEDFAJDI;
			flag = true;
		}
		if (PAOHKGDADGN())
		{
			LHFJJNIIAJL();
		}
		if (flag)
		{
			switch (MKOGEDFAJDI)
			{
			case PAIMLFMLGHC.DzAdvData:
				LHOFPPHGCPB.NNEAILPGLLB(InputDialogID, out IDADMCFELPL);
				break;
			case PAIMLFMLGHC.SysAdvData:
				IDADMCFELPL = new MANAIJCFABP();
				AEBDAEDPKEK.DIAJGCHFGJA(ref IDADMCFELPL);
				break;
			}
			LIKHCJFIEKD.HLKOMMPHIOF(IDADMCFELPL);
		}
	}

	public void PHMCCLKFPGI()
	{
		CAKGKFOELFG(PAIMLFMLGHC.SysAdvData);
		LIKHCJFIEKD.BFHJFJAJPAC("分支选项测试");
	}

	public void IDMGKMIIAMG()
	{
		CAKGKFOELFG(PAIMLFMLGHC.DzAdvData);
		LIKHCJFIEKD.BFHJFJAJPAC(InputDialogID.ToString());
	}

	public void LJHJDMKCOKH(BaseEventData DMLAAAJAFLL)
	{
		if (LIKHCJFIEKD != null)
		{
			LIKHCJFIEKD.JHADMKBKGBK.HGJBECPBFHG(DMLAAAJAFLL);
		}
	}

	private bool PAOHKGDADGN()
	{
		if (!(null == Ins))
		{
			return LIKHCJFIEKD == null;
		}
		return true;
	}

	private void LateUpdate()
	{
		if (LIKHCJFIEKD != null)
		{
			LIKHCJFIEKD.KBIEPEIGKDF();
		}
	}

	private void Update()
	{
		if (LIKHCJFIEKD != null)
		{
			LIKHCJFIEKD.Update();
		}
	}

	public void EMEPOKPJMHO()
	{
		if (LIKHCJFIEKD != null)
		{
			LIKHCJFIEKD.EMEPOKPJMHO();
			IDADMCFELPL = null;
			LIKHCJFIEKD = null;
			CBKPFODNJLH = PAIMLFMLGHC.None;
		}
	}

	private void LHFJJNIIAJL()
	{
		EMEPOKPJMHO();
		Ins = this;
		LIKHCJFIEKD = AKNEMKAJKAJ.LHFJJNIIAJL();
		LKPKEOCIFAI.LBMFBKMKOMM(FFHMEDHDOCG.DDEILPGDLMM());
		LKPKEOCIFAI.ICHGFPBHBIM.ForcePreLoadAll();
		LanguageDataManager.Instance.GOKENNHLHMN(DMKMMCGGAKC.CN);
		testWindow.AFCNKFAELJK = LIKHCJFIEKD.DODOMMJADIE;
		testSelectWindow.AFCNKFAELJK = LIKHCJFIEKD.DODOMMJADIE;
		LIKHCJFIEKD.DODOMMJADIE.COICFJGIJMP.KONNMGPFOCE(testWindow);
		LIKHCJFIEKD.DODOMMJADIE.COICFJGIJMP.AIJKHJDLJNA();
	}

	public void DHJBLGANIJL()
	{
	}
}
