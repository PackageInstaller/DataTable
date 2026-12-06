using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RandomUpdateBg : MonoBehaviour
{
	private struct HKFGJNEOFKA
	{
		public Sprite HOLIGFLIEDK;

		public string FGEANDDHBBM;

		public string CKDEHPPKOEB;
	}

	public Text txtTitle;

	public Text txtDesc;

	public Image imageBackground;

	public float timeInterval = 15f;

	public List<Sprite> ImageList = new List<Sprite>();

	public List<string> TitleList = new List<string>();

	public List<string> DescList = new List<string>();

	private bool PILLFEGGAHL;

	private float LECHOOBAHMN;

	private HKFGJNEOFKA GIJBLHBEJIN;

	private List<HKFGJNEOFKA> NMIPEGDKAFG = new List<HKFGJNEOFKA>();

	private void Update()
	{
		if (PILLFEGGAHL)
		{
			LECHOOBAHMN += Time.deltaTime;
			if (LECHOOBAHMN >= timeInterval)
			{
				LECHOOBAHMN = 0f;
				IEHELNOGDLE();
			}
		}
	}

	private void FDPDAKJBCLF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GEMMKPNEPIO();
	}

	private void GEMMKPNEPIO()
	{
		NMIPEGDKAFG.Clear();
		for (int i = 0; i < ImageList.Count; i++)
		{
			HKFGJNEOFKA item = new HKFGJNEOFKA
			{
				HOLIGFLIEDK = ImageList.get_Item(i),
				FGEANDDHBBM = ((i >= TitleList.Count) ? "" : TitleList.get_Item(i)),
				CKDEHPPKOEB = ((i >= DescList.Count) ? "" : MHCKECCEIAH.CBFNDBOIDOD(DescList.get_Item(i)))
			};
			NMIPEGDKAFG.Add(item);
		}
	}

	private void Start()
	{
		GEMMKPNEPIO();
		IEHELNOGDLE();
		PILLFEGGAHL = true;
	}

	private void IEHELNOGDLE()
	{
		if (imageBackground != null)
		{
			int index = Random.Range(0, NMIPEGDKAFG.Count - 1);
			GIJBLHBEJIN = NMIPEGDKAFG.get_Item(index);
			NMIPEGDKAFG.RemoveAt(index);
			if (NMIPEGDKAFG.Count <= 0)
			{
				GEMMKPNEPIO();
			}
			if (GIJBLHBEJIN.HOLIGFLIEDK != null)
			{
				imageBackground.sprite = GIJBLHBEJIN.HOLIGFLIEDK;
				txtTitle.text = ((GIJBLHBEJIN.FGEANDDHBBM == null) ? "" : GIJBLHBEJIN.FGEANDDHBBM);
				txtDesc.text = ((GIJBLHBEJIN.CKDEHPPKOEB == null) ? "" : GIJBLHBEJIN.CKDEHPPKOEB);
			}
		}
	}
}
