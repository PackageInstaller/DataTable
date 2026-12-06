using System;
using CommonFrameWork;
using UnityEngine;

namespace GF2.Battle;

public class MagicFieldEffectCtrl : MonoBehaviour
{
	private static readonly Vector3 KEDKDBNFCJF = new Vector3(0f, 0f, 0f);

	private static readonly Vector3 KOEODCJFJFN = new Vector3(0f, 180f, 0f);

	private static readonly Vector3 IDLMGMIAKJP = new Vector3(0f, 90f, 0f);

	private static readonly Vector3 DOOABEABNIE = new Vector3(0f, 270f, 0f);

	public float maxScale = 0.9f;

	public float minScale = 0.6f;

	private Camera HKCJENBLAFI;

	private Camera FGPFOOEEIMP;

	private ParticleSystem CEKHFFMMODN;

	public void OnDestroy()
	{
		CEKHFFMMODN = null;
		HKCJENBLAFI = null;
		FGPFOOEEIMP = null;
	}

	public void Start()
	{
		HKCJENBLAFI = NKKIJGDCLGA.NKAPEHMHMDB;
		FGPFOOEEIMP = Singleton<KOOODOBOGBA>.Instance.HJHBDOIFGHJ(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		CEKHFFMMODN = GetComponentInChildren<ParticleSystem>();
	}

	private void FANJFGBMDJN(Camera NKAPEHMHMDB, bool AMFOGCOALCN)
	{
		float num;
		if (!AMFOGCOALCN)
		{
			num = 1f;
			transform.localScale = Vector3.one * num;
			return;
		}
		float num2 = Math.Abs(1.5f - NKAPEHMHMDB.transform.position.y);
		if (num2 < 3f)
		{
			num2 = 0f;
		}
		if (num2 > 12f)
		{
			num2 = 12f;
		}
		num = minScale + num2 / 12f * (maxScale - minScale);
		if (num > maxScale)
		{
			num = maxScale;
		}
		else if (num < minScale)
		{
			num = minScale;
		}
		CEKHFFMMODN.transform.localScale = Vector3.one * num;
	}

	public void LateUpdate()
	{
		Transform transform = HKCJENBLAFI.transform;
		if (transform.localEulerAngles.y <= 45f || transform.localEulerAngles.y > 315f)
		{
			base.transform.eulerAngles = KEDKDBNFCJF;
		}
		else if (transform.localEulerAngles.y > 45f && transform.localEulerAngles.y <= 135f)
		{
			base.transform.eulerAngles = IDLMGMIAKJP;
		}
		else if (transform.localEulerAngles.y > 135f && transform.localEulerAngles.y <= 225f)
		{
			base.transform.eulerAngles = KOEODCJFJFN;
		}
		else if (transform.localEulerAngles.y > 225f && transform.localEulerAngles.y <= 315f)
		{
			base.transform.eulerAngles = DOOABEABNIE;
		}
		FANJFGBMDJN(HKCJENBLAFI, AMFOGCOALCN: true);
	}
}
