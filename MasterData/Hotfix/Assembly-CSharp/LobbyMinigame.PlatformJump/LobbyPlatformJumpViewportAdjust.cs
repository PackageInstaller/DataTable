using UnityEngine;

namespace LobbyMinigame.PlatformJump;

[ExecuteAlways]
[RequireComponent(typeof(Camera))]
public class LobbyPlatformJumpViewportAdjust : MonoBehaviour
{
	private Camera IGDNDKGPKKB;

	[SerializeField]
	private float _minAspectRatio;

	[SerializeField]
	private float _maxAspectRatio;

	private void Awake()
	{
		IGDNDKGPKKB = GetComponent<Camera>();
		if (Application.isPlaying)
		{
			BCKJKBNKHCP();
		}
	}

	private void BCKJKBNKHCP()
	{
		float num = (float)Screen.width / (float)Screen.height;
		float num2 = num / _minAspectRatio;
		float num3 = _maxAspectRatio / num;
		if (num2 < 1f)
		{
			GFKCLOFCNMA(1f, num2, 0f, (1f - num2) / 2f);
		}
		else if (num3 < 1f)
		{
			GFKCLOFCNMA(num3, 1f, (1f - num3) / 2f, 0f);
		}
		else
		{
			GFKCLOFCNMA(1f, 1f, 0f, 0f);
		}
	}

	public LobbyPlatformJumpViewportAdjust()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void Update()
	{
	}

	private void GFKCLOFCNMA(float IEPEBCKJHKF, float PMLLAOBEDGB, float MDLJCPCEJCM, float JNMGEKPDOCF)
	{
		Rect rect = IGDNDKGPKKB.rect;
		rect.width = IEPEBCKJHKF;
		rect.height = PMLLAOBEDGB;
		rect.x = MDLJCPCEJCM;
		rect.y = JNMGEKPDOCF;
		IGDNDKGPKKB.rect = rect;
	}
}
