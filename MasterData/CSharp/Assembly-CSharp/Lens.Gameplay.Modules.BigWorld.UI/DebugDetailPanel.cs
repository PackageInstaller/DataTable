using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class DebugDetailPanel : MonoBehaviour
{
	public EntityHandle entity;

	public LText idTxt;

	public LInputField inputfield;

	public Text positionTxt;

	public Text speedTxt;

	public Text lockPositionTxt;

	public Text lockTargetTxt;

	public LImage cdImg;

	public LImage godBtn;

	public LText elementText;

	private List<DebugSkillBtn> m_skillBtn = new List<DebugSkillBtn>();

	private ISystem elementSystem;

	private StringBuilder builder;

	public Transform skillNode;

	public DebugSkillBtn skillBtn;

	private static Material material = null;

	private static Vector3[] verts = new Vector3[8];

	private static readonly int[] quads = new int[24]
	{
		0, 1, 2, 3, 4, 7, 6, 5, 0, 4,
		5, 1, 1, 5, 6, 2, 2, 6, 7, 3,
		4, 0, 3, 7
	};

	private void Start()
	{
	}

	private void Render(ScriptableRenderContext scriptableRenderContext, Camera _camera)
	{
		if (entity != null && entity.entity.data.lockTarget != null)
		{
			if (material == null)
			{
				material = AssetManager.Instance.NewMaterial("DebugDetailPanel", Shader.Find("Hidden/ColliderView"));
			}
			Vector3 position = entity.entity.data.lockTarget.entity.data.transform.position;
			Quaternion rotation = entity.entity.data.lockTarget.entity.data.transform.rotation;
			Quaternion quaternion = new Quaternion(rotation.x, rotation.y, rotation.z, rotation.w);
			MyVector3 myVector = new MyVector3(0.5f.ToFloat(), 0.5f.ToFloat(), 0.5f.ToFloat());
			Vector3 vector = position;
			MyVector3 myVector2 = myVector / 2;
			MyVector3 myVector3 = position.ToVector3();
			Vector3[] array = new Vector3[4]
			{
				vector + quaternion * new Vector3(-myVector2.x, 0f, myVector2.y),
				vector + quaternion * new Vector3(myVector2.x, 0f, myVector2.y),
				vector + quaternion * new Vector3(myVector2.x, 0f, -myVector2.y),
				vector + quaternion * new Vector3(-myVector2.x, 0f, -myVector2.y)
			};
			int num = 10;
			material.color = Color.red;
			material.SetPass(0);
			MyFloat y = myVector3.y;
			verts[0] = new Vector3(array[0].x, y, array[0].z);
			verts[1] = new Vector3(array[1].x, y, array[1].z);
			verts[2] = new Vector3(array[2].x, y, array[2].z);
			verts[3] = new Vector3(array[3].x, y, array[3].z);
			verts[4] = new Vector3(array[0].x, y + num, array[0].z);
			verts[5] = new Vector3(array[1].x, y + num, array[1].z);
			verts[6] = new Vector3(array[2].x, y + num, array[2].z);
			verts[7] = new Vector3(array[3].x, y + num, array[3].z);
			GL.Begin(1);
			RenderWireframeQuads(verts, quads);
			GL.End();
		}
	}

	public static void RenderWireframeQuads(Vector3[] verts, int[] quads)
	{
		for (int i = 0; i < quads.Length; i += 4)
		{
			Vector3 v = verts[quads[i]];
			Vector3 v2 = verts[quads[i + 1]];
			Vector3 v3 = verts[quads[i + 2]];
			Vector3 v4 = verts[quads[i + 3]];
			GL.Vertex(v);
			GL.Vertex(v2);
			GL.Vertex(v2);
			GL.Vertex(v3);
			GL.Vertex(v3);
			GL.Vertex(v4);
			GL.Vertex(v4);
			GL.Vertex(v);
		}
	}

	public void Open(EntityHandle entity)
	{
		if (entity == null)
		{
			return;
		}
		RenderPipelineManager.endCameraRendering += Render;
		this.entity = entity;
		idTxt.text = entity.entity.data.entityId.ToString();
		if (elementSystem == null)
		{
			List<ISystem> list = typeof(Entity).GetProperty("m_systems", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(entity) as List<ISystem>;
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i) is AliveElementSystem)
				{
					elementSystem = list.get_Item(i);
					break;
				}
			}
		}
		List<SkillProperty.Skill> skills = entity.GetEntity<AliveEntity>().data.skillProperty.skills;
		for (int j = 0; j < skills.Count; j++)
		{
			DebugSkillBtn debugSkillBtn = Object.Instantiate(skillBtn, skillNode);
			debugSkillBtn.gameObject.SetActive(value: true);
			debugSkillBtn.Init(skills.get_Item(j), entity);
			m_skillBtn.Add(debugSkillBtn);
		}
	}

	private void OnDisable()
	{
		RenderPipelineManager.endCameraRendering -= Render;
		if (material != null)
		{
			AssetManager.Instance.DestroyNewAsset(material);
			material = null;
		}
	}

	public void Close()
	{
		entity = null;
		elementSystem = null;
		for (int i = 0; i < m_skillBtn.Count; i++)
		{
			Object.Destroy(m_skillBtn.get_Item(i).gameObject);
		}
		m_skillBtn.Clear();
	}

	private void Update()
	{
		if (entity == null)
		{
			return;
		}
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		positionTxt.text = aliveEntity.data.transform.position.ToString();
		speedTxt.text = aliveEntity.data.aliveProperty.moveSpeed.ToString();
		lockPositionTxt.text = aliveEntity.data.lockPosition.ToString();
		if (aliveEntity.data.lockTarget != null)
		{
			lockTargetTxt.text = aliveEntity.data.lockTarget.entity.data.entityId.ToString();
		}
		else
		{
			lockTargetTxt.text = "Null";
		}
		if (elementSystem != null)
		{
			if (builder == null)
			{
				builder = new StringBuilder();
			}
			builder.Clear();
			foreach (IElement item in (List<IElement>)typeof(AliveElementSystem).GetField("m_elementList", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(elementSystem))
			{
				builder.AppendLine($"{item.elementId} - {item.configName}" + " - " + item.numberLayers + "层");
			}
			elementText.text = builder.ToString();
		}
		bool flag = true;
		List<SkillProperty.Skill> skills = aliveEntity.data.skillProperty.skills;
		for (int i = 0; i < skills.Count; i++)
		{
			if (skills.get_Item(i).coolDown.coolDown != 0)
			{
				flag = false;
				break;
			}
		}
		cdImg.color = (flag ? Color.gray : Color.white);
		godBtn.color = (DebugCmdManager.IsDaddy(entity.entity.data.entityId) ? Color.gray : Color.white);
	}

	public void Dead()
	{
		_ = entity;
	}

	public void RefreshCD()
	{
		if (entity != null)
		{
			DebugCmdManager.Cmd("refreshcd " + entity.entity.data.entityId);
		}
	}

	public void God()
	{
		if (DebugCmdManager.IsDaddy(entity.entity.data.entityId))
		{
			DebugCmdManager.RemoveFromDaddy(entity.entity.data.entityId);
		}
		else
		{
			DebugCmdManager.BecomeDaddy(entity.entity.data.entityId);
		}
	}

	public void AddElement()
	{
		if (entity != null)
		{
			int result = 0;
			int.TryParse(inputfield.text, out result);
			if (result > 0)
			{
				DebugCmdManager.Cmd($"addelement|{entity.entity.data.entityId}|{entity.entity.data.entityId}|{result}");
			}
		}
	}

	public void RecpverSP()
	{
		if (entity != null)
		{
			DebugCmdManager.Cmd("recoversp " + entity.entity.data.entityId);
		}
	}

	public void NoCD()
	{
		if (entity != null)
		{
			DebugCmdManager.Cmd("nocd " + entity.entity.data.entityId);
		}
	}

	public void HalfHP()
	{
		if (entity != null)
		{
			_ = entity.GetEntity<AliveEntity>().data;
		}
	}
}
