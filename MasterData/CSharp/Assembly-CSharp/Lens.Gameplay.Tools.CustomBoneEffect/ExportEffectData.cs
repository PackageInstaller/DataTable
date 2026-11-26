using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Lens.Framework.Extension;
using Lens.Gameplay.Managers.Avatar;
using Lens.Gameplay.Tools.MagicaCloth;
using MagicaCloth2;
using UnityEngine;

namespace Lens.Gameplay.Tools.CustomBoneEffect;

[ExecuteAlways]
public class ExportEffectData : MonoBehaviour
{
	public enum ExportEffectType
	{
		FBX,
		Prefab
	}

	[Serializable]
	public class TranNode
	{
		public int hash;

		public string path;

		public Transform tran;

		public int rootHash;

		public int parentHash;

		[NonReorderable]
		public int[] childHashes;

		public bool isRemove;

		public virtual void UpdateNode(CustomDictionary<int, TranNode> nodeDict, int rootHash, int parentHash, Transform tran)
		{
			isRemove = false;
			path = (nodeDict.ContainsKey(parentHash) ? Path.Combine(nodeDict[parentHash].path, tran.name).Replace("\\", "/") : "");
			this.parentHash = parentHash;
			hash = AvatarUtils.StringToHash(path);
			rootHash = ((rootHash == 0) ? hash : rootHash);
			this.rootHash = rootHash;
			nodeDict.Add(hash, this);
			this.tran = tran;
			childHashes = new int[tran.childCount];
			for (int i = 0; i < tran.childCount; i++)
			{
				Transform child = tran.GetChild(i);
				Renderer component = child.GetComponent<Renderer>();
				if ((bool)component)
				{
					RendererNode rendererNode = new RendererNode();
					rendererNode.UpdateMeshNode(nodeDict, rootHash, hash, child, component);
					childHashes[i] = rendererNode.hash;
				}
				else
				{
					TranNode tranNode = new TranNode();
					tranNode.UpdateNode(nodeDict, rootHash, hash, child);
					childHashes[i] = tranNode.hash;
				}
			}
		}

		public virtual List<UpdateBase> CheckUpdate(CustomDictionary<int, TranNode> nodeDict, List<UpdateBase> list = null)
		{
			if (list == null)
			{
				list = new List<UpdateBase>();
			}
			if (!tran.IsNull())
			{
				for (int num = tran.childCount - 1; num >= 0; num--)
				{
					Transform child = tran.GetChild(num);
					int num2 = -1;
					for (int i = 0; i < childHashes.Length; i++)
					{
						if (nodeDict[childHashes[i]].tran.Equals(child))
						{
							num2 = i;
						}
					}
					if (num2 == -1)
					{
						if (UpdateMagicaBoneCloth.IsUpdateType(child))
						{
							list.Add(new UpdateMagicaBoneCloth(Path.Combine(path, child.name).Replace("\\", "/").Replace("\\", "/"), nodeDict[rootHash].tran.name, UpdateMagicaBoneCloth.GetComponent(child), UpdateType.Add));
						}
						else if (UpdateMagicaBoneSpring.IsUpdateType(child))
						{
							list.Add(new UpdateMagicaBoneSpring(Path.Combine(path, child.name).Replace("\\", "/").Replace("\\", "/"), nodeDict[rootHash].tran.name, UpdateMagicaBoneSpring.GetComponent(child), UpdateType.Add));
						}
						else if (UpdateMagicaCapsuleCollider.IsUpdateType(child))
						{
							list.Add(new UpdateMagicaCapsuleCollider(Path.Combine(path, child.name).Replace("\\", "/").Replace("\\", "/"), nodeDict[rootHash].tran.name, tran.name, UpdateMagicaCapsuleCollider.GetComponent(child), UpdateType.Add));
						}
						else if (UpdateMagicaPlaneCollider.IsUpdateType(child))
						{
							list.Add(new UpdateMagicaPlaneCollider(Path.Combine(path, child.name).Replace("\\", "/").Replace("\\", "/"), nodeDict[rootHash].tran.name, tran.name, UpdateMagicaPlaneCollider.GetComponent(child), UpdateType.Add));
						}
						else if (UpdateMagicaSphereCollider.IsUpdateType(child))
						{
							list.Add(new UpdateMagicaSphereCollider(Path.Combine(path, child.name).Replace("\\", "/").Replace("\\", "/"), nodeDict[rootHash].tran.name, tran.name, UpdateMagicaSphereCollider.GetComponent(child), UpdateType.Add));
						}
						else if (UpdateMagicaCloth2.IsUpdateType(child))
						{
							list.Add(new UpdateMagicaCloth2(Path.Combine(path, child.name).Replace("\\", "/").Replace("\\", "/"), nodeDict[rootHash].tran.name, UpdateMagicaCloth2.GetComponent(child), UpdateType.Add));
						}
						else if (UpdateMagicaCloth2CapsuleCollider.IsUpdateType(child))
						{
							list.Add(new UpdateMagicaCloth2CapsuleCollider(Path.Combine(path, child.name).Replace("\\", "/").Replace("\\", "/"), nodeDict[rootHash].tran.name, tran.name, UpdateMagicaCloth2CapsuleCollider.GetComponent(child), UpdateType.Add));
						}
						else if (UpdateMagicaCloth2SphereCollider.IsUpdateType(child))
						{
							list.Add(new UpdateMagicaCloth2SphereCollider(Path.Combine(path, child.name).Replace("\\", "/").Replace("\\", "/"), nodeDict[rootHash].tran.name, tran.name, UpdateMagicaCloth2SphereCollider.GetComponent(child), UpdateType.Add));
						}
						else if (UpdateMagicaCloth2PlaneCollider.IsUpdateType(child))
						{
							list.Add(new UpdateMagicaCloth2PlaneCollider(Path.Combine(path, child.name).Replace("\\", "/").Replace("\\", "/"), nodeDict[rootHash].tran.name, tran.name, UpdateMagicaCloth2PlaneCollider.GetComponent(child), UpdateType.Add));
						}
						else
						{
							list.Add(new UpdateTran(Path.Combine(path, child.name).Replace("\\", "/").Replace("\\", "/"), path, child, UpdateType.Add));
						}
					}
				}
			}
			for (int j = 0; j < childHashes.Length; j++)
			{
				nodeDict[childHashes[j]].CheckUpdate(nodeDict, list);
			}
			return list;
		}

		public virtual void DebugPath(CustomDictionary<int, TranNode> nodeDict)
		{
			Debug.Log(path);
			for (int i = 0; i < childHashes.Length; i++)
			{
				nodeDict[childHashes[i]].DebugPath(nodeDict);
			}
		}
	}

	public enum UpdateType
	{
		Add,
		Remove,
		Change
	}

	public enum EffectType
	{
		Prefab,
		Material
	}

	public class UpdateBase
	{
		public UpdateType updateType;

		public string path;

		public UpdateBase(string path, UpdateType updateType)
		{
			this.path = path;
			this.updateType = updateType;
		}
	}

	public class UpdateTran : UpdateBase
	{
		public Transform tran;

		public string parentPath;

		public UpdateTran(string path, string parentPath, Transform tran, UpdateType updateType)
			: base(path, updateType)
		{
			this.parentPath = parentPath;
			this.tran = tran;
		}
	}

	public class UpdateMaterial : UpdateBase
	{
		public Material material;

		public string rendererName;

		public UpdateMaterial(string path, string rendererName, Material material, UpdateType updateType)
			: base(path, updateType)
		{
			this.rendererName = rendererName;
			this.material = material;
		}
	}

	public class UpdateMagicaBoneCloth : UpdateBase
	{
		public MagicaBoneCloth boneCloth;

		public string name;

		public string rootName;

		public UpdateMagicaBoneCloth(string path, string rootName, MagicaBoneCloth boneCloth, UpdateType updateType)
			: base(path, updateType)
		{
			this.boneCloth = boneCloth;
			name = boneCloth.name;
			this.rootName = Regex.Replace(rootName, "_lod[0-9]|__[A-Za-z0-9]+", "");
		}

		public static bool IsUpdateType(Transform tran)
		{
			return !GetComponent(tran).IsNull();
		}

		public static MagicaBoneCloth GetComponent(Transform tran)
		{
			return tran.GetComponent<MagicaBoneCloth>();
		}
	}

	public class UpdateMagicaBoneSpring : UpdateBase
	{
		public MagicaBoneSpring boneSpring;

		public string name;

		public string rootName;

		public UpdateMagicaBoneSpring(string path, string rootName, MagicaBoneSpring boneSpring, UpdateType updateType)
			: base(path, updateType)
		{
			this.boneSpring = boneSpring;
			name = boneSpring.name;
			this.rootName = Regex.Replace(rootName, "_lod[0-9]|__[A-Za-z0-9]+", "");
		}

		public static bool IsUpdateType(Transform tran)
		{
			return !GetComponent(tran).IsNull();
		}

		public static MagicaBoneSpring GetComponent(Transform tran)
		{
			return tran.GetComponent<MagicaBoneSpring>();
		}
	}

	public class UpdateMagicaCapsuleCollider : UpdateBase
	{
		public Lens.Gameplay.Tools.MagicaCloth.MagicaCapsuleCollider collider;

		public string name;

		public string parentName;

		public string rootName;

		public UpdateMagicaCapsuleCollider(string path, string rootName, string parentName, Lens.Gameplay.Tools.MagicaCloth.MagicaCapsuleCollider collider, UpdateType updateType)
			: base(path, updateType)
		{
			this.collider = collider;
			name = collider.name;
			this.parentName = parentName;
			this.rootName = Regex.Replace(rootName, "_lod[0-9]|__[A-Za-z0-9]+", "");
		}

		public static bool IsUpdateType(Transform tran)
		{
			return !GetComponent(tran).IsNull();
		}

		public static Lens.Gameplay.Tools.MagicaCloth.MagicaCapsuleCollider GetComponent(Transform tran)
		{
			return tran.GetComponent<Lens.Gameplay.Tools.MagicaCloth.MagicaCapsuleCollider>();
		}
	}

	public class UpdateMagicaPlaneCollider : UpdateBase
	{
		public Lens.Gameplay.Tools.MagicaCloth.MagicaPlaneCollider collider;

		public string name;

		public string parentName;

		public string rootName;

		public UpdateMagicaPlaneCollider(string path, string rootName, string parentName, Lens.Gameplay.Tools.MagicaCloth.MagicaPlaneCollider collider, UpdateType updateType)
			: base(path, updateType)
		{
			this.collider = collider;
			name = collider.name;
			this.parentName = parentName;
			this.rootName = Regex.Replace(rootName, "_lod[0-9]|__[A-Za-z0-9]+", "");
		}

		public static bool IsUpdateType(Transform tran)
		{
			return !GetComponent(tran).IsNull();
		}

		public static Lens.Gameplay.Tools.MagicaCloth.MagicaPlaneCollider GetComponent(Transform tran)
		{
			return tran.GetComponent<Lens.Gameplay.Tools.MagicaCloth.MagicaPlaneCollider>();
		}
	}

	public class UpdateMagicaSphereCollider : UpdateBase
	{
		public Lens.Gameplay.Tools.MagicaCloth.MagicaSphereCollider collider;

		public string name;

		public string parentName;

		public string rootName;

		public UpdateMagicaSphereCollider(string path, string rootName, string parentName, Lens.Gameplay.Tools.MagicaCloth.MagicaSphereCollider collider, UpdateType updateType)
			: base(path, updateType)
		{
			this.collider = collider;
			name = collider.name;
			this.parentName = parentName;
			this.rootName = Regex.Replace(rootName, "_lod[0-9]|__[A-Za-z0-9]+", "");
		}

		public static bool IsUpdateType(Transform tran)
		{
			return !GetComponent(tran).IsNull();
		}

		public static Lens.Gameplay.Tools.MagicaCloth.MagicaSphereCollider GetComponent(Transform tran)
		{
			return tran.GetComponent<Lens.Gameplay.Tools.MagicaCloth.MagicaSphereCollider>();
		}
	}

	[Serializable]
	public class RendererNode : TranNode
	{
		[NonReorderable]
		public Material[] materials;

		public void UpdateMeshNode(CustomDictionary<int, TranNode> nodeDict, int rootHash, int parentHash, Transform tran, Renderer meshRenderer)
		{
			materials = new Material[meshRenderer.sharedMaterials.Length];
			meshRenderer.sharedMaterials.CopyTo(materials, 0);
			UpdateNode(nodeDict, rootHash, parentHash, tran);
		}

		public override List<UpdateBase> CheckUpdate(CustomDictionary<int, TranNode> nodeDict, List<UpdateBase> list = null)
		{
			base.CheckUpdate(nodeDict, list);
			if (list == null)
			{
				list = new List<UpdateBase>();
			}
			if (!materials.IsNull())
			{
				Renderer component = tran.GetComponent<Renderer>();
				for (int num = component.sharedMaterials.Length - 1; num >= 0; num--)
				{
					int num2 = -1;
					for (int i = 0; i < materials.Length; i++)
					{
						if (materials[i].Equals(component.sharedMaterials[num]))
						{
							num2 = i;
						}
					}
					if (num2 == -1)
					{
						list.Add(new UpdateMaterial(path, component.name, component.sharedMaterials[num], UpdateType.Add));
					}
				}
			}
			return list;
		}

		public override void DebugPath(CustomDictionary<int, TranNode> nodeDict)
		{
			string text = path;
			for (int i = 0; i < materials.Length; i++)
			{
				text = text + "|" + materials[i].name;
			}
			Debug.Log(text);
			for (int j = 0; j < childHashes.Length; j++)
			{
				nodeDict[childHashes[j]].DebugPath(nodeDict);
			}
		}
	}

	public class UpdateMagicaCloth2 : UpdateBase
	{
		public MagicaCloth2.MagicaCloth magicaCloth;

		public string name;

		public string rootName;

		public UpdateMagicaCloth2(string path, string rootName, MagicaCloth2.MagicaCloth magicaCloth, UpdateType updateType)
			: base(path, updateType)
		{
			this.magicaCloth = magicaCloth;
			name = magicaCloth.name;
			this.rootName = Regex.Replace(rootName, "_lod[0-9]|__[A-Za-z0-9]+", "");
		}

		public static bool IsUpdateType(Transform tran)
		{
			return !GetComponent(tran).IsNull();
		}

		public static MagicaCloth2.MagicaCloth GetComponent(Transform tran)
		{
			return tran.GetComponent<MagicaCloth2.MagicaCloth>();
		}
	}

	public class UpdateMagicaCloth2CapsuleCollider : UpdateBase
	{
		public MagicaCloth2.MagicaCapsuleCollider collider;

		public string name;

		public string parentName;

		public string rootName;

		public UpdateMagicaCloth2CapsuleCollider(string path, string rootName, string parentName, MagicaCloth2.MagicaCapsuleCollider collider, UpdateType updateType)
			: base(path, updateType)
		{
			this.collider = collider;
			name = collider.name;
			this.parentName = parentName;
			this.rootName = Regex.Replace(rootName, "_lod[0-9]|__[A-Za-z0-9]+", "");
		}

		public static bool IsUpdateType(Transform tran)
		{
			return !GetComponent(tran).IsNull();
		}

		public static MagicaCloth2.MagicaCapsuleCollider GetComponent(Transform tran)
		{
			return tran.GetComponent<MagicaCloth2.MagicaCapsuleCollider>();
		}
	}

	public class UpdateMagicaCloth2SphereCollider : UpdateBase
	{
		public MagicaCloth2.MagicaSphereCollider collider;

		public string name;

		public string parentName;

		public string rootName;

		public UpdateMagicaCloth2SphereCollider(string path, string rootName, string parentName, MagicaCloth2.MagicaSphereCollider collider, UpdateType updateType)
			: base(path, updateType)
		{
			this.collider = collider;
			name = collider.name;
			this.parentName = parentName;
			this.rootName = Regex.Replace(rootName, "_lod[0-9]|__[A-Za-z0-9]+", "");
		}

		public static bool IsUpdateType(Transform tran)
		{
			return !GetComponent(tran).IsNull();
		}

		public static MagicaCloth2.MagicaSphereCollider GetComponent(Transform tran)
		{
			return tran.GetComponent<MagicaCloth2.MagicaSphereCollider>();
		}
	}

	public class UpdateMagicaCloth2PlaneCollider : UpdateBase
	{
		public MagicaCloth2.MagicaPlaneCollider collider;

		public string name;

		public string parentName;

		public string rootName;

		public UpdateMagicaCloth2PlaneCollider(string path, string rootName, string parentName, MagicaCloth2.MagicaPlaneCollider collider, UpdateType updateType)
			: base(path, updateType)
		{
			this.collider = collider;
			name = collider.name;
			this.parentName = parentName;
			this.rootName = Regex.Replace(rootName, "_lod[0-9]|__[A-Za-z0-9]+", "");
		}

		public static bool IsUpdateType(Transform tran)
		{
			return !GetComponent(tran).IsNull();
		}

		public static MagicaCloth2.MagicaPlaneCollider GetComponent(Transform tran)
		{
			return tran.GetComponent<MagicaCloth2.MagicaPlaneCollider>();
		}
	}

	[HideInInspector]
	public ExportEffectType exportEffectType;

	public List<EffectData> effectAssets = new List<EffectData>();

	public List<TranNode> rootNodes = new List<TranNode>();

	public List<CustomDictionary<int, TranNode>> nodeDicts = new List<CustomDictionary<int, TranNode>>();

	public const string assetConfigPath = "Assets/Arts/Effect/BoneEffect/";

	private void OnEnable()
	{
	}

	[ContextMenu("Check")]
	public void Check()
	{
		for (int i = 0; i < rootNodes.Count; i++)
		{
			List<UpdateBase> list = rootNodes.get_Item(i).CheckUpdate(nodeDicts.get_Item(i));
			for (int j = 0; j < list.Count; j++)
			{
				Debug.Log(list.get_Item(j).path);
			}
		}
	}

	private void OnDisable()
	{
	}
}
