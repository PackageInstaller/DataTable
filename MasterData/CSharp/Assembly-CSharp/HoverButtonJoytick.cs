using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;
using UnityEngine.EventSystems;

public class HoverButtonJoytick : Joystick
{
	[SerializeField]
	private float moveThreshold = 1f;

	public HoverComponent[] hoverComponents;

	public float MoveThreshold
	{
		get
		{
			return moveThreshold;
		}
		set
		{
			moveThreshold = Mathf.Abs(value);
		}
	}

	protected override void Start()
	{
		MoveThreshold = moveThreshold;
		base.Start();
		UIManager.Hide(background.transform, hide: true);
	}

	public override void OnPointerDown(PointerEventData eventData)
	{
		UIManager.Hide(background.transform, hide: false);
		base.OnPointerDown(eventData);
	}

	public override void OnPointerUp(PointerEventData eventData)
	{
		for (int i = 0; i < hoverComponents.Length; i++)
		{
			if (hoverComponents[i].Hovered())
			{
				hoverComponents[i].onClick?.Invoke();
				break;
			}
		}
		UIManager.Hide(background.transform, hide: true);
		base.OnPointerUp(eventData);
	}

	protected override void HandleInput(float magnitude, Vector2 normalised, Vector2 radius, Camera cam)
	{
		_ = moveThreshold;
		base.HandleInput(magnitude, normalised, radius, cam);
	}
}
