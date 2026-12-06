using CommonFrameWork;
using UnityEngine;

namespace TarodevController;

public class PlayerAnimator : MonoBehaviour
{
	[SerializeField]
	private Animator _anim;

	[SerializeField]
	private AudioSource _source;

	[SerializeField]
	private LayerMask _groundMask;

	[SerializeField]
	private ParticleSystem _jumpParticles;

	[SerializeField]
	private ParticleSystem _launchParticles;

	[SerializeField]
	private ParticleSystem _moveParticles;

	[SerializeField]
	private ParticleSystem _landParticles;

	[SerializeField]
	private AudioClip[] _footsteps;

	private HocoldPlayerController ADJLDNENEON;

	private bool ANMEAMKDOJI;

	private ParticleSystem.MinMaxGradient BPCNHNOGDEI;

	private Vector2 AEMDBAEHJHI;

	private Vector3 FDNNDMIBFEN = new Vector3(1f, 1f, 1f);

	private Vector3 ENDCMANJNKK = new Vector3(-1f, 1f, 1f);

	private Vector3 GEMFDICKGIG = new Vector3(1f, 1f, 1f);

	private Vector3 IFOLFMMCCKO = new Vector3(1f, -1f, 1f);

	private static readonly int EPOCHGFNEBE = Animator.StringToHash("Grounded");

	private static readonly int AGDHFPELBNA = Animator.StringToHash("IdleSpeed");

	private static readonly int CLMHNJMBDPH = Animator.StringToHash("Jump");

	private static readonly int HPBDAAFAEAN = Animator.StringToHash("Reverse");

	private static readonly int LIIFAFPPFIM = Animator.StringToHash("Dash");

	private static readonly int NLIFFHKNCKI = Animator.StringToHash("Fall");

	private static readonly int AOAOIAGIBME = Animator.StringToHash("DashDir");

	private void Awake()
	{
		ADJLDNENEON = GetComponentInParent<HocoldPlayerController>();
	}

	private void LateUpdate()
	{
		if (ADJLDNENEON == null)
		{
			return;
		}
		if (ADJLDNENEON.HAFDBGFHFHF)
		{
			_anim.SetTrigger(HPBDAAFAEAN);
		}
		if (ADJLDNENEON.PKIHBGJAECH)
		{
			_anim.SetBool(LIIFAFPPFIM, value: true);
			_anim.SetFloat(AOAOIAGIBME, ADJLDNENEON.Dashdir);
			return;
		}
		_anim.SetBool(LIIFAFPPFIM, value: false);
		if (ADJLDNENEON.MFNIMLPMJMJ.BDFDDDMNJBL != 0f)
		{
			transform.localScale = ((ADJLDNENEON.MFNIMLPMJMJ.BDFDDDMNJBL > 0f) ? FDNNDMIBFEN : ENDCMANJNKK);
		}
		ADJLDNENEON.gameObject.transform.localScale = ((!MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.isReverse) ? GEMFDICKGIG : IFOLFMMCCKO);
		_anim.SetFloat(AGDHFPELBNA, Mathf.Lerp(0f, 1f, Mathf.Abs(ADJLDNENEON.MFNIMLPMJMJ.BDFDDDMNJBL)));
		if (ADJLDNENEON.JKOCEBEHFHH)
		{
			_anim.SetTrigger(EPOCHGFNEBE);
			_anim.ResetTrigger(NLIFFHKNCKI);
		}
		if (ADJLDNENEON.BDKLFDGMKDJ)
		{
			_anim.SetTrigger(CLMHNJMBDPH);
			_anim.ResetTrigger(EPOCHGFNEBE);
		}
		if (ADJLDNENEON.OHMEJACBLNF)
		{
			_anim.SetTrigger(NLIFFHKNCKI);
			_anim.ResetTrigger(EPOCHGFNEBE);
		}
	}
}
