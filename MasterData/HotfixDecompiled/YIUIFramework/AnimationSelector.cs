[RequireComponent(typeof(Animator))]
public class AnimationSelector : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
{
	[SerializeField]
	public string selectedAnimationName;

	private Animator animator;

	private void Awake()
	{
		if (WrappersManagerImpl.IsPatched(17))
		{
			WrappersManagerImpl.GetPatch(17).__Gen_Wrap_11(this);
		}
		else
		{
			animator = GetComponent<Animator>();
		}
	}

	private void OnEnable()
	{
		if (WrappersManagerImpl.IsPatched(18))
		{
			WrappersManagerImpl.GetPatch(18).__Gen_Wrap_11(this);
			return;
		}
		animator.enabled = false;
		animator.StopPlayback();
		animator.Rebind();
		transform.localScale = Vector3.one;
	}

	public void PlaySelectedAnimation()
	{
		if (WrappersManagerImpl.IsPatched(19))
		{
			WrappersManagerImpl.GetPatch(19).__Gen_Wrap_11(this);
		}
		else if (!(animator == null))
		{
			if (!string.IsNullOrEmpty(selectedAnimationName))
			{
				animator.enabled = true;
				animator.Play(selectedAnimationName, 0, 0f);
			}
			else
			{
				UnityEngine.Debug.LogWarning("No animation selected!");
			}
		}
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		if (WrappersManagerImpl.IsPatched(20))
		{
			WrappersManagerImpl.GetPatch(20).__Gen_Wrap_12(this, eventData);
		}
		else
		{
			PlaySelectedAnimation();
		}
	}
}
