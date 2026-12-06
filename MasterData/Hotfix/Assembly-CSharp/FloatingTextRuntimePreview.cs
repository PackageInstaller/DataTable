using FloatingTextSystem;
using UnityEngine;

public class FloatingTextRuntimePreview : MonoBehaviour
{
	[Header("预览目标")]
	[SerializeField]
	private Transform m_Target;

	[Header("世界坐标偏移")]
	[SerializeField]
	private Vector3 m_WorldOffset = new Vector3(0f, 2f, 0f);

	[Header("是否显示GUI按钮")]
	[SerializeField]
	private bool m_ShowGUIButtons = true;

	[Header("是否支持快捷键")]
	[SerializeField]
	private bool m_EnableHotKeys = true;

	[Header("测试文本")]
	[SerializeField]
	private string m_TestText = "测试文本";

	private FloatingTextConfig LJLMABMBDMF()
	{
		if (FloatingTextManager.IMEHFOJFKKB == null)
		{
			return null;
		}
		return FloatingTextManager.IMEHFOJFKKB.INPCDELNIBI();
	}

	private void OnGUI()
	{
		if (!m_ShowGUIButtons)
		{
			return;
		}
		FloatingTextConfig floatingTextConfig = LJLMABMBDMF();
		GUILayout.BeginArea(new Rect(20f, 20f, 260f, 400f), GUI.skin.box);
		GUILayout.Label("飘字运行时预览");
		if (floatingTextConfig == null)
		{
			GUILayout.Label("Config: NULL");
			GUILayout.EndArea();
			return;
		}
		if (floatingTextConfig.indexes == null || floatingTextConfig.indexes.Count == 0)
		{
			GUILayout.Label("Indexes: Empty");
			GUILayout.EndArea();
			return;
		}
		for (int i = 0; i < floatingTextConfig.indexes.Count; i++)
		{
			FloatingTextConfigIndex floatingTextConfigIndex = floatingTextConfig.indexes.get_Item(i);
			if (floatingTextConfigIndex != null)
			{
				FloatingTextPreset aIHIBIFENJL = floatingTextConfig.IPBEMEBOPGP(floatingTextConfigIndex.configId);
				FloatingTextEmitter emitter = floatingTextConfigIndex.emitter;
				string text = ((i >= 9) ? JOHPFKNKHDL(floatingTextConfigIndex, aIHIBIFENJL, emitter) : (i + 1 + ". " + JOHPFKNKHDL(floatingTextConfigIndex, aIHIBIFENJL, emitter)));
				if (GUILayout.Button(text, GUILayout.Height(30f)))
				{
					FFGKACHIKCF(aIHIBIFENJL, emitter);
				}
			}
		}
		GUILayout.Space(8f);
		GUILayout.Label("快捷键: 1 ~ 9（对应前9个索引）");
		GUILayout.EndArea();
	}

	private void FFGKACHIKCF(FloatingTextPreset AIHIBIFENJL, FloatingTextEmitter LJOMPOBEGII)
	{
		if (FloatingTextManager.IMEHFOJFKKB == null)
		{
			Debug.LogWarning("FloatingTextRuntimePreview: FloatingTextManager.Instance is null.");
		}
		else if (AIHIBIFENJL == null)
		{
			Debug.LogWarning("FloatingTextRuntimePreview: preset is null.");
		}
		else if (LJOMPOBEGII == null)
		{
			Debug.LogWarning("FloatingTextRuntimePreview: animation preset is null.");
		}
		else
		{
			FloatingTextManager.IMEHFOJFKKB.FJCKNDEFDKB(AIHIBIFENJL, LJOMPOBEGII, GFAJJODGKCP(), m_TestText);
		}
	}

	private string JOHPFKNKHDL(FloatingTextConfigIndex FALLGNKNIDL, FloatingTextPreset AIHIBIFENJL, FloatingTextEmitter LJOMPOBEGII)
	{
		string text = ((AIHIBIFENJL != null) ? AIHIBIFENJL.name : "未绑定样式");
		string text2 = ((LJOMPOBEGII != null) ? LJOMPOBEGII.name : "未绑定动画");
		return string.Concat(FALLGNKNIDL.type, " / ", text, " / ", text2);
	}

	private Vector3 GFAJJODGKCP()
	{
		if (m_Target != null)
		{
			return m_Target.position + m_WorldOffset;
		}
		return transform.position + m_WorldOffset;
	}

	private void AKJMDOEKAIL(FloatingTextConfigIndex FALLGNKNIDL, FloatingTextConfig OHOBGIGFMNL)
	{
		if (FALLGNKNIDL != null && !(OHOBGIGFMNL == null))
		{
			FloatingTextPreset aIHIBIFENJL = OHOBGIGFMNL.IPBEMEBOPGP(FALLGNKNIDL.configId);
			FloatingTextEmitter emitter = FALLGNKNIDL.emitter;
			FFGKACHIKCF(aIHIBIFENJL, emitter);
		}
	}

	private void Update()
	{
		if (!m_EnableHotKeys)
		{
			return;
		}
		FloatingTextConfig floatingTextConfig = LJLMABMBDMF();
		if (!(floatingTextConfig == null) && floatingTextConfig.indexes != null)
		{
			int count = floatingTextConfig.indexes.Count;
			if (count > 0 && Input.GetKeyDown(KeyCode.Alpha1))
			{
				AKJMDOEKAIL(floatingTextConfig.indexes.get_Item(0), floatingTextConfig);
			}
			if (count > 1 && Input.GetKeyDown(KeyCode.Alpha2))
			{
				AKJMDOEKAIL(floatingTextConfig.indexes.get_Item(1), floatingTextConfig);
			}
			if (count > 2 && Input.GetKeyDown(KeyCode.Alpha3))
			{
				AKJMDOEKAIL(floatingTextConfig.indexes.get_Item(2), floatingTextConfig);
			}
			if (count > 3 && Input.GetKeyDown(KeyCode.Alpha4))
			{
				AKJMDOEKAIL(floatingTextConfig.indexes.get_Item(3), floatingTextConfig);
			}
			if (count > 4 && Input.GetKeyDown(KeyCode.Alpha5))
			{
				AKJMDOEKAIL(floatingTextConfig.indexes.get_Item(4), floatingTextConfig);
			}
			if (count > 5 && Input.GetKeyDown(KeyCode.Alpha6))
			{
				AKJMDOEKAIL(floatingTextConfig.indexes.get_Item(5), floatingTextConfig);
			}
			if (count > 6 && Input.GetKeyDown(KeyCode.Alpha7))
			{
				AKJMDOEKAIL(floatingTextConfig.indexes.get_Item(6), floatingTextConfig);
			}
			if (count > 7 && Input.GetKeyDown(KeyCode.Alpha8))
			{
				AKJMDOEKAIL(floatingTextConfig.indexes.get_Item(7), floatingTextConfig);
			}
			if (count > 8 && Input.GetKeyDown(KeyCode.Alpha9))
			{
				AKJMDOEKAIL(floatingTextConfig.indexes.get_Item(8), floatingTextConfig);
			}
		}
	}
}
