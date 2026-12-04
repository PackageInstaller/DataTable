using UnityEngine;

namespace CSnap.Client;

public class LobbyScenePrefabComponent_BanPickReadyEnter : LobbyScenePrefabComponent
{
	[SerializeField]
	private SpriteRenderer[] roleCardSpriteRenderers;

	[SerializeField]
	private Texture pvpBgTex;

	[SerializeField]
	private Texture pveBgTex;

	[SerializeField]
	private Renderer bgWallRenderer;

	[SerializeField]
	private Renderer bgFloorRenderer;

	[SerializeField]
	private GameObject temporaryLightPrefab;

	private static readonly int BaseMap = Shader.PropertyToID("_BaseMap");

	public void SetRoleCard(int index, int iconId)
	{
		if (index >= 0 && index <= roleCardSpriteRenderers.Length && !(roleCardSpriteRenderers[index] == null))
		{
			UIUtils.SetImageAsync(iconId, roleCardSpriteRenderers[index]);
		}
	}

	private void OnDestroy()
	{
		SpriteRenderer[] array = roleCardSpriteRenderers;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].sprite = null;
		}
	}

	protected override void OnChangeForceRendering(bool isOff)
	{
		UIUtils.SetActive(temporaryLightPrefab, !isOff);
	}

	public void ChangeMode(bool isPVE)
	{
		MaterialPropertyBlock block = new MaterialPropertyBlock();
		Texture tex = (isPVE ? pveBgTex : pvpBgTex);
		ChangeBg(bgWallRenderer, tex);
		ChangeBg(bgFloorRenderer, tex);
		block.Clear();
		void ChangeBg(Renderer target, Texture value)
		{
			target.GetPropertyBlock(block, 0);
			block.SetTexture(BaseMap, value);
			target.SetPropertyBlock(block);
		}
	}
}
