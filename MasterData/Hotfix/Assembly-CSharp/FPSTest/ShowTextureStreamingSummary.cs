using UnityEngine;

namespace FPSTest;

public class ShowTextureStreamingSummary : MonoBehaviour
{
	public float X = 10f;

	public float Y = 20f;

	public int MemoryBudgetPercentThreshold = 80;

	public int TextureStreamingPercentThreshold = 50;

	private ulong IHAOIPBEBAJ;

	private Rect GINADMAEKPE;

	public bool StreamingTextureDiscardUnusedMips;

	public void OnGUI()
	{
		GINADMAEKPE = new Rect(X, Y, (float)Screen.width - X, (float)Screen.height - Y);
		GUI.color = Color.red;
		if (!SystemInfo.supportsMipStreaming)
		{
			LIKDJPIGFAF("Texture streaming unsupported");
		}
		if (!QualitySettings.streamingMipmapsActive)
		{
			LIKDJPIGFAF("Texture streaming disabled");
			return;
		}
		if (QualitySettings.streamingMipmapsMemoryBudget == 0f)
		{
			LIKDJPIGFAF("No texture streaming budget");
			return;
		}
		if (Texture.totalTextureMemory == 0L)
		{
			LIKDJPIGFAF("No texture memory needed");
			return;
		}
		if (Texture.desiredTextureMemory > IHAOIPBEBAJ)
		{
			IHAOIPBEBAJ = Texture.desiredTextureMemory;
		}
		ulong num = (ulong)(1048576f * QualitySettings.streamingMipmapsMemoryBudget);
		float num2 = (float)(100 * Texture.desiredTextureMemory) / (float)num;
		LIKDJPIGFAF($"Memory budget utilisation {num2:0.0}% of {EIDPNPBLKMJ(num)} texture budget");
		if (IHAOIPBEBAJ > num)
		{
			ulong mICLJJNHJEA = IHAOIPBEBAJ - num;
			LIKDJPIGFAF($"Memory exceeds budget by {EIDPNPBLKMJ(mICLJJNHJEA)}");
		}
		else
		{
			ulong mICLJJNHJEA2 = Texture.totalTextureMemory - IHAOIPBEBAJ;
			float num3 = (float)(100 * IHAOIPBEBAJ) / (float)Texture.totalTextureMemory;
			LIKDJPIGFAF($"Memory saving at least {EIDPNPBLKMJ(mICLJJNHJEA2)} with streaming enabled ( at {num3:0.0}% of original {EIDPNPBLKMJ(Texture.totalTextureMemory)}) - ignoring caching");
		}
		if (num2 < (float)MemoryBudgetPercentThreshold)
		{
			LIKDJPIGFAF($"Reduce the Memory Budget closer to {EIDPNPBLKMJ(Texture.desiredTextureMemory)}");
		}
		else if (Texture.desiredTextureMemory > num)
		{
			LIKDJPIGFAF($"Raise Memory Budget above {EIDPNPBLKMJ(Texture.desiredTextureMemory)}");
		}
		float num4 = (float)(100 * (Texture.totalTextureMemory - Texture.nonStreamingTextureMemory)) / (float)Texture.totalTextureMemory;
		if (num4 < (float)TextureStreamingPercentThreshold)
		{
			LIKDJPIGFAF($"Mark more textures streaming to improve savings ({num4:0.0}% texture memory marked as streaming)");
		}
		if (!Texture.streamingTextureDiscardUnusedMips)
		{
			LIKDJPIGFAF("Consider turning on Texture.streamingTextureDiscardUnusedMips to analyse without cached textures");
		}
		LIKDJPIGFAF($"desiredTextureMemory {EIDPNPBLKMJ(Texture.desiredTextureMemory)}");
		LIKDJPIGFAF($"nonStreamingTextureMemory {EIDPNPBLKMJ(Texture.nonStreamingTextureMemory)}");
		LIKDJPIGFAF($"totalTextureMemory {EIDPNPBLKMJ(Texture.totalTextureMemory)}");
	}

	private void LIKDJPIGFAF(string EFAOABPGIJN)
	{
		float num = GUI.skin.font.lineHeight;
		GUI.Label(GINADMAEKPE, EFAOABPGIJN);
		GINADMAEKPE.y += num;
	}

	public void Start()
	{
		IHAOIPBEBAJ = 0uL;
	}

	public string EIDPNPBLKMJ(ulong MICLJJNHJEA)
	{
		return $"{(float)MICLJJNHJEA / 1048576f:0.0}M";
	}

	private void OnEnable()
	{
		QualitySettings.streamingMipmapsActive = true;
	}

	private void OnDisable()
	{
		QualitySettings.streamingMipmapsActive = false;
	}
}
