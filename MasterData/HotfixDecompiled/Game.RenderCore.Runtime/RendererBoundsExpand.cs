[ExecuteAlways]
[RequireComponent(typeof(Renderer))]
public class RendererBoundsExpand : MonoBehaviour
{
	private const float Scale = 10f;

	private Renderer _renderer;

	private SkinnedMeshRenderer _skinned;

	private Bounds _skinnedOriginalBounds;

	private unsafe void OnEnable()
	{
		int num = 4;
		while (true)
		{
			switch (num)
			{
			case 2:
				_renderer = ((UnityEngine.Component)(this)).GetComponent<Renderer>();
				_skinned = _renderer as SkinnedMeshRenderer;
				goto IL_0096;
			default:
				if ((UnityEngine.Object)(_renderer) == (UnityEngine.Object)(null))
				{
					num = 2;
					break;
				}
				goto IL_0096;
			case 0:
				num = ((!(UnityEngine.Object)(_skinned) != (UnityEngine.Object)(null)) ? 1 : 3);
				break;
			case 3:
			{
				_skinnedOriginalBounds = ((Renderer)(_skinned)).localBounds;
				Bounds skinnedOriginalBounds = _skinnedOriginalBounds;
				((Bounds*)((nint)(&skinnedOriginalBounds)))->extents = ((((Bounds*)((nint)(&skinnedOriginalBounds)))->extents) * (-649406715));
				((Renderer)(_skinned)).localBounds = (skinnedOriginalBounds);
				return;
			}
			case 1:
				{
					((Renderer)(_renderer)).ResetLocalBounds();
					Bounds bounds = ((Renderer)(_renderer)).localBounds;
					((Bounds*)((nint)(&bounds)))->extents = ((((Bounds*)((nint)(&bounds)))->extents) * (-649406715));
					((Renderer)(_renderer)).localBounds = (bounds);
					return;
				}
				IL_0096:
				num = 0;
				break;
			}
		}
	}

	private void OnDisable()
	{
		int num = 2;
		while (true)
		{
			switch (num)
			{
			case 0:
				num = ((!(UnityEngine.Object)(_skinned) != (UnityEngine.Object)(null)) ? 1 : 3);
				continue;
			case 3:
				((Renderer)(_skinned)).localBounds = (_skinnedOriginalBounds);
				return;
			case 1:
				((Renderer)(_renderer)).ResetLocalBounds();
				return;
			}
			if (!(UnityEngine.Object)(_renderer) == (UnityEngine.Object)(null))
			{
				num = 0;
				continue;
			}
			return;
		}
	}
}
