using TMPro;
using UnityEngine;

namespace CSnap.Client;

public class LobbyScenePrefabComponent_BanPickNormal : LobbyScenePrefabComponent
{
	[SerializeField]
	private Sprite pvpBgSp;

	[SerializeField]
	private Sprite pveBgSp;

	[SerializeField]
	private SpriteRenderer bgRenderer;

	private TextMeshPro _textRoleName;

	private TextMeshPro TextRoleName
	{
		get
		{
			if (_textRoleName == null)
			{
				_textRoleName = GetComponentInChildren<TextMeshPro>();
			}
			return _textRoleName;
		}
	}

	public void SetRoleName(string str)
	{
		if (TextRoleName != null)
		{
			TextRoleName.SetText(str);
		}
	}

	public void ChangeMode(bool isPVE)
	{
		Sprite sprite = (isPVE ? pveBgSp : pvpBgSp);
		bgRenderer.sprite = sprite;
	}
}
