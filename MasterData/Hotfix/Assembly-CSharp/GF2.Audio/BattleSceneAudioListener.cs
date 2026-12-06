using UnityEngine;

namespace GF2.Audio;

public class BattleSceneAudioListener : MonoBehaviour
{
	private GameObject GDLEOKDBOJD;

	private static BattleSceneAudioListener HIBKCGELMJI;

	public static BattleSceneAudioListener IMEHFOJFKKB => HIBKCGELMJI;

	public BattleSceneAudioListener()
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

	private void Awake()
	{
		if (HIBKCGELMJI == null)
		{
			HIBKCGELMJI = this;
		}
	}

	public void MLCBIPNBJLE(GameObject IEELGIJIDAL)
	{
		GDLEOKDBOJD = IEELGIJIDAL;
	}

	private void Update()
	{
		Camera camera = NKKIJGDCLGA.NKAPEHMHMDB;
		if (GDLEOKDBOJD != null && camera != null)
		{
			transform.position = (GDLEOKDBOJD.transform.position + camera.transform.position) / 2f;
		}
	}

	private void OnDestroy()
	{
		HIBKCGELMJI = null;
	}
}
