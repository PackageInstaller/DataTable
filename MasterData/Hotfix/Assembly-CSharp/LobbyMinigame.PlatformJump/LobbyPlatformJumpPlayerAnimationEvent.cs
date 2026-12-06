using LogEngine;
using UnityEngine;

namespace LobbyMinigame.PlatformJump;

public class LobbyPlatformJumpPlayerAnimationEvent : MonoBehaviour
{
	public enum HFMEBJLKBPD
	{

	}

	[SerializeField]
	private Animator _anim;

	private LobbyPlatformJumpPlayerController ADJLDNENEON;

	private Vector3 FDNNDMIBFEN = new Vector3(1f, 1f, 1f);

	private Vector3 ENDCMANJNKK = new Vector3(-1f, 1f, 1f);

	private static readonly int EPOCHGFNEBE = Animator.StringToHash("Grounded");

	private static readonly int AGDHFPELBNA = Animator.StringToHash("IdleSpeed");

	private static readonly int CLMHNJMBDPH = Animator.StringToHash("Jump");

	private static readonly int HPBDAAFAEAN = Animator.StringToHash("Reverse");

	private static readonly int LIIFAFPPFIM = Animator.StringToHash("Dash");

	private static readonly int NLIFFHKNCKI = Animator.StringToHash("Fall");

	public void BMJBCLNKOHL(string ILCCKGIIDBC)
	{
		int layerIndex = _anim.GetLayerIndex(ILCCKGIIDBC);
		if (layerIndex != -1)
		{
			BMJBCLNKOHL(layerIndex);
		}
		else
		{
			LoggerHelper.Error("Layer not found: " + ILCCKGIIDBC);
		}
	}

	public void BMJBCLNKOHL(int DBCJOJGIAGB)
	{
		_anim.SetLayerWeight(DBCJOJGIAGB, 1f);
		for (int i = 0; i < _anim.layerCount; i++)
		{
			if (i != DBCJOJGIAGB)
			{
				_anim.SetLayerWeight(i, 0f);
			}
		}
	}

	private void LateUpdate()
	{
		if (!(ADJLDNENEON == null))
		{
			if (ADJLDNENEON.isMoving)
			{
				transform.localScale = (ADJLDNENEON.isMovingLeft ? (ENDCMANJNKK * 0.5f) : (FDNNDMIBFEN * 0.5f));
				_anim.SetFloat(AGDHFPELBNA, Mathf.Lerp(0f, 1f, Mathf.Abs(ADJLDNENEON.inputValue)));
			}
			if (ADJLDNENEON.jumpThisFrame)
			{
				_anim.SetTrigger(CLMHNJMBDPH);
				_anim.ResetTrigger(EPOCHGFNEBE);
			}
			if (ADJLDNENEON.fallThisFrame)
			{
				_anim.SetTrigger(NLIFFHKNCKI);
				_anim.ResetTrigger(EPOCHGFNEBE);
			}
		}
	}

	private void Awake()
	{
		ADJLDNENEON = GetComponentInParent<LobbyPlatformJumpPlayerController>();
		_anim = GetComponent<Animator>();
	}
}
