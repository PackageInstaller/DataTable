using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class SkillCastNotificationComponent : MonoBehaviour
{
	public Entity unit;

	public LText SkillNameText;

	public float displayPosX = 300f;

	public float hidePosX = -300f;

	public float moveDuration = 0.5f;

	public float displayDuration = 3f;

	private float finishTime;

	private TweenerCore<Vector3, Vector3, VectorOptions> moveHandler;

	private RectTransform rectTransform;

	private void Awake()
	{
		rectTransform = GetComponent<RectTransform>();
	}

	public void Play(Entity _unit, string text)
	{
		unit = _unit;
		if (finishTime > 0f)
		{
			finishTime = Time.time + displayDuration;
			return;
		}
		if (moveHandler != null)
		{
			moveHandler.Kill();
		}
		moveHandler = rectTransform.DOLocalMoveX(displayPosX, moveDuration);
		SkillNameText.text = text;
		finishTime = Time.time + displayDuration;
	}

	private void Update()
	{
		if (finishTime > 0f && Time.time > finishTime)
		{
			unit = null;
			moveHandler = transform.DOLocalMoveX(hidePosX, moveDuration);
			finishTime = -1f;
		}
	}
}
