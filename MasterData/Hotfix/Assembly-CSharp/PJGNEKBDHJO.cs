using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class PJGNEKBDHJO : IALDMMBIMPE
{
	private GameObject BIGJKJILLPN;

	private string EFEOKBDJHIK = "Assets/ArtsResource/Effect/TimeLine/P_ScreenStop.prefab";

	protected override OEPPBAJLEHL ONINIDALKHL
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	protected override bool GGCMJEPFFIN => true;

	protected override void KMOJODPFGFL()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1110015u, CJKAOJPGNDK);
	}

	private void CJKAOJPGNDK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!(BIGJKJILLPN == null))
		{
			GameObject gameObject = Object.Instantiate(BIGJKJILLPN);
			gameObject.transform.SetParent(KKBBOCJAIJI.transform);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.SetActive(value: true);
		}
	}

	public PJGNEKBDHJO(GameObject GHOGAOMOFMP)
		: base(GHOGAOMOFMP)
	{
	}

	protected override void DOOCCEOCFCO()
	{
		BIGJKJILLPN = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE(EFEOKBDJHIK) as GameObject;
		BIGJKJILLPN.SetActive(value: false);
	}

	protected override void PPDFDNHBAIB()
	{
		if (BIGJKJILLPN != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(BIGJKJILLPN);
			BIGJKJILLPN = null;
		}
	}

	protected override void KEINKKPOJNL()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1110015u, CJKAOJPGNDK);
	}
}
