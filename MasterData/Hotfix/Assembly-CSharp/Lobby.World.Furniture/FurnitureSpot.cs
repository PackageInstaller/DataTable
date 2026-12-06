using System;
using System.Collections.Generic;
using Google.Protobuf.Collections;
using UnityEngine;

namespace Lobby.World.Furniture;

[RequireComponent(typeof(FurnitureBinding))]
[DisallowMultipleComponent]
public class FurnitureSpot : MonoBehaviour
{
	public static uint ChangingSpotId;

	public static uint ChangingGunId;

	[SerializeField]
	public bool ShowGizmos = true;

	[SerializeField]
	public bool ShowOnlyWhenSelected = true;

	[SerializeField]
	public List<SpotItemData> SpotItemDatas;

	private FurnitureBinding NGDDIIBGNLA;

	private Dictionary<uint, SpotItemData> OOGECKHKIGN = new Dictionary<uint, SpotItemData>();

	public Color SectorColor = Color.yellow;

	public int Segments = 50;

	private void MPCNKJNKGOL()
	{
		NGDDIIBGNLA = GetComponent<FurnitureBinding>();
		if (NGDDIIBGNLA == null)
		{
			Debug.LogError("游戏对象 " + gameObject.name + " 缺少 FurnitureBinding 组件！", this);
			return;
		}
		SpotItemDatas.Clear();
		OOGECKHKIGN.Clear();
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.FLPCOBADCDF.GetDataById(NGDDIIBGNLA.LogicArtConnectID)?.IEFEGJGGKMH;
		if (repeatedField == null)
		{
			Debug.LogError("游戏对象 " + gameObject.name + " 没有交互点配置", this);
			UnityEngine.Object.Destroy(this);
		}
		else if (repeatedField != null)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				KIFAHDCJPML dataById = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(repeatedField[i]);
				SpotItemData spotItemData = new SpotItemData();
				spotItemData.SpotId = repeatedField[i];
				spotItemData.SpotLocation = new Vector3(dataById.KHIIAHDOGJN.get_Item(0), dataById.KHIIAHDOGJN.get_Item(1), dataById.KHIIAHDOGJN.get_Item(2));
				spotItemData.SpotRotation = new Vector3(dataById.CAEKEIIOBAJ.get_Item(0), dataById.CAEKEIIOBAJ.get_Item(1), dataById.CAEKEIIOBAJ.get_Item(2));
				spotItemData.InterFov = ((dataById.EFPAAOKHFNE <= 0.0) ? ((double)LKPKEOCIFAI.IHMIGPPBMCB.EEPDOBOLKOJ) : dataById.EFPAAOKHFNE);
				spotItemData.InterDistance = ((dataById.APAOMODIFMA <= 0.0) ? ((double)LKPKEOCIFAI.IHMIGPPBMCB.FPBOHBPJEIK) : dataById.APAOMODIFMA);
				SpotItemDatas.Add(spotItemData);
				OOGECKHKIGN.Add(repeatedField[i], spotItemData);
			}
		}
	}

	private void NGLMGGFMBEL()
	{
		if (!ShowGizmos || SpotItemDatas == null)
		{
			return;
		}
		for (int i = 0; i < SpotItemDatas.Count; i++)
		{
			SpotItemData spotItemData = SpotItemDatas.get_Item(i);
			Vector3 vector = transform.TransformPoint(spotItemData.SpotLocation);
			Gizmos.color = SectorColor;
			Vector3 vector2 = Quaternion.Euler(spotItemData.SpotRotation) * Vector3.forward;
			Vector3 vector3 = transform.TransformDirection(vector2.normalized);
			Vector3 normalized = Vector3.Cross(Vector3.up, vector3).normalized;
			float num = (float)spotItemData.InterFov * 0.5f * ((float)Math.PI / 180f);
			float num2 = (float)spotItemData.InterFov * ((float)Math.PI / 180f) / (float)Segments;
			Vector3 vector4 = vector + vector3 * (float)spotItemData.InterDistance;
			for (int j = 0; j <= Segments; j++)
			{
				float f = 0f - num + num2 * (float)j;
				Vector3 vector5 = vector + (vector3 * Mathf.Cos(f) + normalized * Mathf.Sin(f)) * (float)spotItemData.InterDistance;
				Gizmos.DrawLine(vector, vector5);
				if (j > 0)
				{
					Gizmos.DrawLine(vector4, vector5);
				}
				vector4 = vector5;
			}
		}
	}

	private void OnDrawGizmos()
	{
		if (ShowGizmos && !ShowOnlyWhenSelected)
		{
			NGLMGGFMBEL();
		}
	}

	public SpotItemData KMHHBACAMJP(uint GHBFIPLHELO)
	{
		OOGECKHKIGN.TryGetValue(GHBFIPLHELO, out var value);
		return value;
	}

	private void Update()
	{
	}

	private void NHEKPBLPFAF()
	{
	}

	private void Start()
	{
		if (SpotItemDatas != null)
		{
			for (int i = 0; i < SpotItemDatas.Count; i++)
			{
				OOGECKHKIGN.Add(SpotItemDatas.get_Item(i).SpotId, SpotItemDatas.get_Item(i));
			}
		}
	}

	private void Awake()
	{
	}

	private void OnDrawGizmosSelected()
	{
		if (ShowGizmos && ShowOnlyWhenSelected)
		{
			NGLMGGFMBEL();
		}
	}
}
