using CommonFrameWork;
using DG.Tweening;
using UnityEngine;

namespace MiniGames.TpsShoot;

public class Defense : MonoBehaviour
{
	private Collider KILFPECINGN;

	public Transform hitPoint;

	public GameObject Broken0;

	public GameObject Broken1;

	public GameObject Broken2;

	public GameObject Broken3;

	public GameObject BrokenComplete;

	private Vector3 GCKHBMMDDBP;

	public float shakeTime = 0.5f;

	public float shakeIntensity = 0.5f;

	public Collider DLOOBNPIJDE()
	{
		return KILFPECINGN;
	}

	private void Awake()
	{
		KBEBLHEANKM.CKHENGIOEJI(transform, DHEOCPONLHG.PPOMFPJJPFJ("TransparentEnvironment"));
		GCKHBMMDDBP = transform.position;
		KILFPECINGN = GetComponentInChildren<Collider>();
		Broken0.KJKHOEOBEPE(JLDANEKNAAH: true);
		Broken1.KJKHOEOBEPE(JLDANEKNAAH: false);
		Broken2.KJKHOEOBEPE(JLDANEKNAAH: false);
		Broken3.KJKHOEOBEPE(JLDANEKNAAH: false);
		BrokenComplete.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public Transform AKAFGKCGJBK()
	{
		return hitPoint;
	}

	public void BEOJMBBFPAO(int LOKMLJIFKIO)
	{
		LCEEHEILKCH lCEEHEILKCH = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.DHEDBNHHBBA(out var _);
		uint num = 0u;
		if (lCEEHEILKCH != null)
		{
			num = lCEEHEILKCH.LLHOLOLDGHL;
		}
		Broken0.KJKHOEOBEPE(num == 4);
		Broken1.KJKHOEOBEPE(num == 3);
		Broken2.KJKHOEOBEPE(num == 2);
		Broken3.KJKHOEOBEPE(num == 1);
		BrokenComplete.KJKHOEOBEPE(num == 0);
		transform.position = GCKHBMMDDBP;
		transform.DOShakePosition(shakeTime, shakeIntensity);
	}
}
