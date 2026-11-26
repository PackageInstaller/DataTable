using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar.CharacterSystem;

public class ColorFader : MonoBehaviour
{
	public enum FadeType
	{
		FadeIn,
		FadeOut
	}

	public DynamicCharacterAvatar DCA;

	private OverlayColorData Color = new OverlayColorData(3);

	public FadeType Fade = FadeType.FadeOut;

	public string ColorName = "Fade";

	public float time = 3f;

	private void Start()
	{
		if (TryGetComponent<DynamicCharacterAvatar>(out DCA))
		{
			Color = DCA.GetColor(ColorName);
			if (Color == null)
			{
				Color = new OverlayColorData(3);
			}
			DCA.SetColor(ColorName, Color, UpdateTexture: false);
		}
	}

	private void Update()
	{
		if (DCA == null)
		{
			return;
		}
		bool flag = false;
		float num = Time.deltaTime / time;
		if (Fade == FadeType.FadeIn)
		{
			Color.channelMask[0].a += num;
			if (Color.channelMask[0].a >= 1f)
			{
				flag = true;
			}
			DCA.SetColor(ColorName, Color);
		}
		else
		{
			Color.channelMask[0].a -= num;
			if (Color.channelMask[0].a <= 0f)
			{
				flag = true;
			}
			DCA.SetColor(ColorName, Color);
		}
		if (flag)
		{
			Object.Destroy(this);
		}
	}
}
