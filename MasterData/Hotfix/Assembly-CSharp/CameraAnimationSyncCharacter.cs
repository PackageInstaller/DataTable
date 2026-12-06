using Framework.Helper;
using UnityEngine;

public class CameraAnimationSyncCharacter : MonoBehaviour
{
	public CommonModel Character;

	public string CharacterAnimation;

	public GameObject Effect;

	private void Awake()
	{
		if (!(Character == null) && !CharacterAnimation.IsNullOrEmpty() && !(Effect == null))
		{
			CommonEffect component = Effect.GetComponent<CommonEffect>();
			if (component != null)
			{
				component.enabled = false;
			}
			Camera componentInChildren = Effect.GetComponentInChildren<Camera>(includeInactive: true);
			if (componentInChildren != null)
			{
				componentInChildren.cullingMask |= 1 << Character.gameObject.layer;
			}
		}
	}

	private void Start()
	{
		if (!(Character == null) && !CharacterAnimation.IsNullOrEmpty() && !(Effect == null))
		{
			Effect.transform.parent = Character.appearance;
			Character.PlayAnimation(CharacterAnimation);
		}
	}
}
