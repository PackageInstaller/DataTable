using System;
using Lens.Framework.Avatar;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class AvatarSerializeData
{
	public int entityId;

	public EEntityType entityType;

	public string raceType;

	public int layerIndex = 7;

	public bool isSync;

	public float capsuleAOIntensity = 1f;

	public float capsuleCompress = 1f;

	public PlayableAnimator animator;

	public AvatarBehaviour modelControl;

	private bool m_isForceUnload;

	[Header("相机和距离")]
	[SerializeField]
	private Camera m_camera;

	public float halfHeight = 0.5f;

	public BoneSerializeData bone = new BoneSerializeData();

	public LodSerializeData lod = new LodSerializeData();

	public PartSerializeData part = new PartSerializeData();

	public MaterialSerializeData material = new MaterialSerializeData();

	public ShadowSerializeData shadow = new ShadowSerializeData();

	public RendererSerializeData renderer = new RendererSerializeData();

	public MagicaClothSerializeData magicaCloth = new MagicaClothSerializeData();

	public MagicaCloth2SerializeData magicaCloth2 = new MagicaCloth2SerializeData();

	public AdditionSerializeData addition = new AdditionSerializeData();

	public bool isForceUnload
	{
		get
		{
			return m_isForceUnload;
		}
		set
		{
			m_isForceUnload = value;
		}
	}

	public Camera camera
	{
		get
		{
			if (m_camera == null)
			{
				m_camera = BiologyUtility.GetDefaultCamera();
			}
			return m_camera;
		}
		set
		{
			m_camera = value;
		}
	}

	public int colorfulId { get; set; }

	public void Reset()
	{
		bone?.Reset();
		lod?.Reset();
		part?.Reset();
		material?.Reset();
		shadow?.Reset();
		renderer?.Reset();
		magicaCloth?.Reset();
		magicaCloth2?.Reset();
	}
}
