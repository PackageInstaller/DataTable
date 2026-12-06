using UnityEngine;

public class BgstretchComponentNew : MonoBehaviour
{
	private float BJKLBJJENPD;

	private float FHLEBLODDPF;

	private ScreenOrientation LKKBKGPEEID;

	private Vector3 BBOLPJINOAG = Vector3.one;

	private Vector2 BOLHDLENOHH = new Vector2(1280f, 720f);

	private Vector2 BNIIIMMDJFJ = Vector2.zero;

	private void Update()
	{
		OOBMAFNFHCM();
	}

	private void OOBMAFNFHCM()
	{
		if ((int)BNIIIMMDJFJ.x != Screen.width || (int)BNIIIMMDJFJ.y != Screen.height)
		{
			float num = (float)Screen.width * 1f / (float)Screen.height;
			float num2 = BOLHDLENOHH.x * 1f / BOLHDLENOHH.y;
			if (num > num2)
			{
				JPPNLLODIIO(num / num2);
			}
			else
			{
				JPPNLLODIIO(num2 / num);
			}
			BNIIIMMDJFJ.x = Screen.width;
			BNIIIMMDJFJ.y = Screen.height;
		}
	}

	private void Awake()
	{
		BBOLPJINOAG = transform.localScale;
		OOBMAFNFHCM();
	}

	private void JPPNLLODIIO(float NLEPJEHDPIN)
	{
		transform.localScale = new Vector3(BBOLPJINOAG.x * NLEPJEHDPIN, BBOLPJINOAG.y * NLEPJEHDPIN, 1f);
	}
}
