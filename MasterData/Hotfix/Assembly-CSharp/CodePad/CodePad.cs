using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace CodePad;

public class CodePad : MonoBehaviour
{
	public float TouchInterval = 1f;

	public float ConfirmDuration = 1f;

	public List<CodeGift> CodeGifts = new List<CodeGift>(9);

	private readonly List<NANFOABLJFE> OBHEBHAEIMA = new List<NANFOABLJFE>();

	private const int CPFHJEHFDDO = 3;

	private const int ABPKLOEABND = 3;

	private float AEKMJACMKLF;

	private float GOKOJJOGDBP;

	private StringBuilder COMEJJHGGNJ = new StringBuilder();

	private bool AKEEHGNEDLN;

	private bool GAJCKEIPIAH;

	public void NLKHLOMDBOG(string CLPIBAHMDDP)
	{
		foreach (CodeGift codeGift in CodeGifts)
		{
			if (CLPIBAHMDDP.Equals(codeGift.giftCode.ToString()))
			{
				codeGift.opened = !codeGift.opened;
				codeGift.giftEvent?.Invoke(codeGift.opened);
				break;
			}
		}
		GOKOJJOGDBP = 0f;
		COMEJJHGGNJ.Clear();
		AKEEHGNEDLN = false;
		GAJCKEIPIAH = false;
	}

	private void NFFBLEOPLCJ(Vector2 HIBJHKBGELE)
	{
		AKEEHGNEDLN = true;
		AEKMJACMKLF = 0f;
		EPENKNODAJE(HIBJHKBGELE);
	}

	public void Start()
	{
		float num = (float)Screen.width / 3f;
		float num2 = (float)Screen.height / 3f;
		int num3 = 9;
		for (int i = 0; i < num3; i++)
		{
			int num4 = i % 3;
			NANFOABLJFE nANFOABLJFE = new NANFOABLJFE();
			HBGIIDGHNLJ iKJAPPDBIEL = new HBGIIDGHNLJ
			{
				AHODKMPDNEP = num * (float)num4,
				HIDMHKCBMGC = num * (float)(num4 + 1)
			};
			nANFOABLJFE.IKJAPPDBIEL = iKJAPPDBIEL;
			int num5 = 3 - i / 3 - 1;
			HBGIIDGHNLJ eAJJNLBOILE = new HBGIIDGHNLJ
			{
				AHODKMPDNEP = num2 * (float)num5,
				HIDMHKCBMGC = num2 * (float)(num5 + 1)
			};
			nANFOABLJFE.EAJJNLBOILE = eAJJNLBOILE;
			nANFOABLJFE.JJHIEGJDPCP = i + 1;
			OBHEBHAEIMA.Add(nANFOABLJFE);
		}
	}

	private void INOPIJKFKFL()
	{
		AKEEHGNEDLN = false;
		AEKMJACMKLF = 0f;
		GAJCKEIPIAH = true;
	}

	private void EPENKNODAJE(Vector2 HIBJHKBGELE)
	{
		foreach (NANFOABLJFE item in OBHEBHAEIMA)
		{
			if (item.DBFOIJGDKAH(HIBJHKBGELE))
			{
				COMEJJHGGNJ.Append(item.JJHIEGJDPCP);
			}
		}
	}

	public void Update()
	{
		Vector2 zero = Vector2.zero;
		if (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer)
		{
			if (GFInput.touchCount == 1 && GFInput.GetTouch(0).phase == TouchPhase.Began)
			{
				zero = GFInput.GetTouch(0).position;
				NFFBLEOPLCJ(zero);
			}
		}
		else if (GFInput.GetMouseButtonUp(0))
		{
			zero = new Vector2(GFInput.mousePosition.x, GFInput.mousePosition.y);
			NFFBLEOPLCJ(zero);
		}
		if (AKEEHGNEDLN)
		{
			AEKMJACMKLF += Time.deltaTime;
			if (AEKMJACMKLF >= TouchInterval)
			{
				INOPIJKFKFL();
			}
		}
		if (GAJCKEIPIAH)
		{
			GOKOJJOGDBP += Time.deltaTime;
			if (GOKOJJOGDBP >= ConfirmDuration)
			{
				NLKHLOMDBOG(COMEJJHGGNJ.ToString());
			}
		}
	}
}
