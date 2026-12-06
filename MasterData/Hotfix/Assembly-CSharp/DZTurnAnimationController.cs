using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;

public class DZTurnAnimationController : MonoBehaviour
{
	public Transform m_Root;

	public Text m_RoundText;

	private bool KDBKFDLHFCH;

	private float CPEDCOJECMA;

	private float DEFLMMOGHLJ = 3f;

	public bool AJFOPBEKJPA => KDBKFDLHFCH;

	public void PPLPIGFMLJO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (Singleton<OGNDAJIEOHA>.Instance.CKLEBMNFDDA)
		{
			StageSide stageSide = (StageSide)IHIJNGMLPPK.PGLIFEADPLM;
			m_Root.gameObject.SetActive(stageSide == StageSide.Player1);
			Singleton<MessageSystemEx>.Instance.SendMessage(67u, this);
			Singleton<MessageSystemEx>.Instance.SendMessage(1101u, this, false);
			int num = Singleton<OGNDAJIEOHA>.Instance.FLELAEACHCH;
			KDBKFDLHFCH = true;
			CPEDCOJECMA = Time.realtimeSinceStartup;
			gameObject.transform.SetAsLastSibling();
			gameObject.SetActive(value: true);
			m_RoundText.text = num.ToString("00");
		}
	}

	private void Update()
	{
		if (AJFOPBEKJPA && Time.realtimeSinceStartup - CPEDCOJECMA >= DEFLMMOGHLJ)
		{
			KDBKFDLHFCH = false;
			Singleton<MessageSystemEx>.Instance.SendMessage(11u, this);
			gameObject.SetActive(value: false);
			Singleton<MessageSystemEx>.Instance.SendMessage(1101u, this, true);
		}
	}

	private void OnDestroy()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(10u, PPLPIGFMLJO);
	}

	private void Awake()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(10u, PPLPIGFMLJO);
	}
}
