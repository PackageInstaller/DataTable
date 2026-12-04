using IQIGame.Rendering;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

[TrackColor(1f, 0.72f, 0.25f)]
[TrackBindingType(typeof(CelLight), TrackBindingFlags.None)]
[TrackClipType(typeof(CelPointLightClip))]
public class CelPointLightTrack : TrackAsset
{
	[SerializeField]
	private UnitEffectClip _sourceEffect;

	[SerializeField]
	private string _lightPath;

	[SerializeField]
	private bool _hasLightPath;

	public UnitEffectClip SourceEffect => _sourceEffect;

	public string LightPath
	{
		get
		{
			if (!_hasLightPath && string.IsNullOrEmpty(_lightPath))
			{
				return null;
			}
			return _lightPath;
		}
	}

	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<CelPointLightMixedBehaviour> scriptPlayable = ScriptPlayable<CelPointLightMixedBehaviour>.Create(graph, inputCount);
		PlayableDirector playableDirector = graph.GetResolver() as PlayableDirector;
		if (playableDirector == null && go != null)
		{
			playableDirector = go.GetComponent<PlayableDirector>();
		}
		scriptPlayable.GetBehaviour().Initialize(graph, playableDirector, this);
		return scriptPlayable;
	}

	public override void GatherProperties(PlayableDirector director, IPropertyCollector driver)
	{
		base.GatherProperties(director, driver);
		CelLight celLight = ((director != null) ? (director.GetGenericBinding(this) as CelLight) : null);
		if (celLight == null || celLight.type != CelLight.LightType.Point)
		{
			return;
		}
		driver.AddFromComponent(celLight.gameObject, celLight);
		bool flag = false;
		bool flag2 = false;
		foreach (TimelineClip clip in GetClips())
		{
			if (clip.asset is CelPointLightClip { template: not null } celPointLightClip)
			{
				flag |= celPointLightClip.template.animatePosition;
				flag2 |= celPointLightClip.template.animateRotation;
			}
		}
		if (flag)
		{
			driver.AddFromName<Transform>(celLight.gameObject, "m_LocalPosition.x");
			driver.AddFromName<Transform>(celLight.gameObject, "m_LocalPosition.y");
			driver.AddFromName<Transform>(celLight.gameObject, "m_LocalPosition.z");
		}
		if (flag2)
		{
			driver.AddFromName<Transform>(celLight.gameObject, "m_LocalRotation.x");
			driver.AddFromName<Transform>(celLight.gameObject, "m_LocalRotation.y");
			driver.AddFromName<Transform>(celLight.gameObject, "m_LocalRotation.z");
			driver.AddFromName<Transform>(celLight.gameObject, "m_LocalRotation.w");
		}
	}

	public static bool TryResolveLight(GameObject root, string lightPath, out CelLight light, out string error)
	{
		light = null;
		error = null;
		if (root == null)
		{
			error = "来源特效实例不存在";
			return false;
		}
		if (lightPath == null)
		{
			error = "尚未采集灯光路径，请在轨道绑定槽拖入来源特效中的点光源";
			return false;
		}
		Transform transform = root.transform;
		if (lightPath.Length > 0)
		{
			string[] array = lightPath.Split('/');
			foreach (string text in array)
			{
				if (text.Length == 0 || text == "." || text == ".." || text.Contains("\\"))
				{
					error = "灯光相对路径不合法：" + lightPath;
					return false;
				}
				Transform transform2 = null;
				for (int j = 0; j < transform.childCount; j++)
				{
					Transform child = transform.GetChild(j);
					if (!(child.name != text))
					{
						if (transform2 != null)
						{
							error = "路径 [" + lightPath + "] 存在同名节点 [" + text + "]，无法唯一定位灯光";
							return false;
						}
						transform2 = child;
					}
				}
				if (transform2 == null)
				{
					error = "来源特效 [" + root.name + "] 内找不到灯光路径 [" + lightPath + "]，调整层级后请重新采集";
					return false;
				}
				transform = transform2;
			}
		}
		CelLight[] components = transform.GetComponents<CelLight>();
		if (components.Length != 1)
		{
			error = $"灯节点 [{transform.name}] 必须且只能有一个 CelLight，当前数量：{components.Length}";
			return false;
		}
		if (components[0].type != CelLight.LightType.Point)
		{
			error = "灯节点 [" + transform.name + "] 不是点光源，点光轨道不能接管场景平行光";
			return false;
		}
		light = components[0];
		return true;
	}
}
