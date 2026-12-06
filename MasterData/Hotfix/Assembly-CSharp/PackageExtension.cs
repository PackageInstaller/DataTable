using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

public class PackageExtension : MonoBehaviour
{
	private abstract class ExtensionEntry
	{
		public bool active;

		public List<Action> listAction = new List<Action>();

		public abstract int ID { get; }

		public ExtensionEntry()
		{
			active = true;
			listAction.Clear();
		}

		public void AddAction(Action ac)
		{
			listAction.Add(ac);
		}

		public void Dispose()
		{
			active = false;
			listAction.Clear();
			listAction = null;
		}
	}

	private class CommonExtensionEntry : ExtensionEntry
	{
		public override int ID => 0;

		public CommonExtensionEntry()
		{
			active = true;
		}
	}

	private class BuddyExtensionEntry : ExtensionEntry
	{
		public override int ID => 1;

		public BuddyExtensionEntry()
		{
			listAction.Add(() =>
			{
				AddItemOnce(1002, 1, 5, 1, 0);
			});
			listAction.Add(() =>
			{
				AddItemOnce(1003, 1, 5, 1, 0);
			});
			listAction.Add(() =>
			{
				AddItemOnce(1004, 1, 5, 1, 0);
			});
			listAction.Add(() =>
			{
				AddItemOnce(1005, 1, 5, 1, 0);
			});
			listAction.Add(() =>
			{
				AddItemOnce(1006, 1, 5, 1, 0);
			});
			listAction.Add(() =>
			{
				AddItemOnce(1007, 1, 5, 1, 0);
			});
			listAction.Add(() =>
			{
				AddItemOnce(1008, 1, 5, 1, 0);
			});
			listAction.Add(() =>
			{
				AddItemOnce(1009, 1, 5, 1, 0);
			});
			listAction.Add(() =>
			{
				AddItemOnce(1010, 1, 5, 1, 0);
			});
			listAction.Add(() =>
			{
				AddItemOnce(1011, 1, 5, 1, 0);
			});
			listAction.Add(() =>
			{
				AddItemOnce(1012, 1, 5, 1, 0);
			});
			listAction.Add(() =>
			{
				AddItemOnce(1013, 1, 5, 1, 0);
			});
		}
	}

	private class EquipExtensionEntry : ExtensionEntry
	{
		public override int ID => 2;
	}

	private class SuitExtensionEntry : ExtensionEntry
	{
		public override int ID => 3;
	}

	private class TeamExtensionEntry : ExtensionEntry
	{
		public override int ID => 4;

		public TeamExtensionEntry()
		{
			listAction.Add(() =>
			{
				AddTeamOnce(3, 4, 1);
			});
		}
	}

	private Queue<Action> _queueActionPocess = new Queue<Action>();

	private List<ExtensionEntry> _listExtensionEntry = new List<ExtensionEntry>();

	private void Awake()
	{
		ExtensionEntry extensionEntry = new BuddyExtensionEntry();
		extensionEntry.AddAction(() =>
		{
			MonoSingleton<PackageExtension>.Get().InvokeLoginAction();
		});
		extensionEntry.AddAction(() =>
		{
			Singleton<PlayerManager>.Get().Master.ShowGirlSystem.UploadShowCaseData(() =>
			{
				MonoSingleton<PackageExtension>.Get().InvokeLoginAction();
			});
		});
		new EquipExtensionEntry();
		new SuitExtensionEntry();
		ExtensionEntry item = new TeamExtensionEntry();
		CommonExtensionEntry commonExtensionEntry = new CommonExtensionEntry();
		commonExtensionEntry.AddAction(() =>
		{
			SetShowBuddy();
		});
		commonExtensionEntry.AddAction(() =>
		{
			SetDefaultPortrait();
		});
		commonExtensionEntry.AddAction(() =>
		{
			SetDefaultBox();
		});
		_listExtensionEntry.Add(extensionEntry);
		_listExtensionEntry.Add(item);
		_listExtensionEntry.Add(commonExtensionEntry);
	}

	private void OnDestroy()
	{
		for (int i = 0; i < _listExtensionEntry.Count; i++)
		{
			_listExtensionEntry.get_Item(i).Dispose();
		}
		_queueActionPocess.Clear();
	}

	public static void AddItemOnce(params int[] itemParams)
	{
		if (itemParams == null || itemParams.Length < 5)
		{
			MonoSingleton<PackageExtension>.Get().InvokeLoginAction();
			return;
		}
		int in_id = itemParams[0];
		int in_num = itemParams[1];
		int in_star = itemParams[2];
		int in_level = itemParams[3];
		int in_entry = itemParams[4];
		Singleton<PlayerManager>.Get().Master.PackageSubSystem.Request_Package__add(in_id, in_num, in_star, in_level, in_entry, () =>
		{
			MonoSingleton<PackageExtension>.Get().InvokeLoginAction();
		});
	}

	public static void AddTeamOnce(params int[] arrBuddyId)
	{
		if (arrBuddyId == null)
		{
			MonoSingleton<PackageExtension>.Get().InvokeLoginAction();
			return;
		}
		Buddy[] array = new Buddy[3];
		for (int i = 0; i < array.Length; i++)
		{
			if (i < arrBuddyId.Length)
			{
				array[i] = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(arrBuddyId[i]);
			}
		}
		Singleton<PlayerManager>.Get().Master.BuddySubSystem.SetMainBuddy(arrBuddyId[0]);
		Singleton<TeamManager>.Get().Proto_SetTeam(1, "队伍1", 0, array, () =>
		{
			MonoSingleton<PackageExtension>.Get().InvokeLoginAction();
		}, () =>
		{
			MonoSingleton<PackageExtension>.Get().InvokeLoginAction();
		}, login: true);
	}

	public static void WearEquip()
	{
		List<ProtoData_Item> itemOfType = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemOfType(102);
		if (itemOfType != null)
		{
			Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
			for (int i = 0; i < collection.Length && i < itemOfType.Count; i++)
			{
				Singleton<EquipManager>.Get().WearEquip(collection[i].ID, itemOfType.get_Item(i).itemId, null, null);
			}
		}
		MonoSingleton<PackageExtension>.Get().InvokeLoginAction();
	}

	public static void WearSuit()
	{
		List<ProtoData_Item> itemOfType = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemOfType(103);
		if (itemOfType != null)
		{
			itemOfType.Sort((ProtoData_Item x, ProtoData_Item y) => (int)(x.itemId - y.itemId));
			int num = 0;
			Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
			for (int num2 = 0; num2 < collection.Length; num2++)
			{
				List<long> list = new List<long>();
				for (int num3 = 0; num3 < 5; num3++)
				{
					if (num + num3 < itemOfType.Count && itemOfType.get_Item(num + num3) != null)
					{
						list.Add(itemOfType.get_Item(num + num3).itemId);
					}
				}
				Singleton<EquipManager>.Get().WearEquip(collection[num2].ID, list, null, null);
				num += 5;
			}
		}
		MonoSingleton<PackageExtension>.Get().InvokeLoginAction();
	}

	public static void SetShowBuddy()
	{
		List<int> list = new List<int>();
		Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
		if (collection != null)
		{
			for (int i = 0; i < 3; i++)
			{
				if (i < collection.Length)
				{
					list.Add(collection[i].ID);
				}
			}
		}
		int[] shows = list.ToArray();
		string url = Proto_Player_setShowBuddy.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Player_setShowBuddy proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				Singleton<PlayerManager>.Get().Master.UpdateShowBuddy(shows);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, shows);
		MonoSingleton<PackageExtension>.Get().InvokeLoginAction();
	}

	public static void SetDefaultPortrait()
	{
		if (Singleton<PlayerManager>.Get().Master.Portrait_headId != 0)
		{
			return;
		}
		int defaultId = 0;
		List<Proto_Player_PortraitState> listPortraitState = Singleton<PlayerManager>.Get().Master.PackageSubSystem.ListPortraitState;
		for (int i = 0; i < listPortraitState.Count; i++)
		{
			GameData_Portrait data = Singleton<DataHub>.Get().GetData<GameData_Portrait>(listPortraitState.get_Item(i).id);
			if (data != null && data.type == 0)
			{
				defaultId = data.ID;
				break;
			}
		}
		if (defaultId > 0)
		{
			string url = Proto_Player_setPortrait.GetUrl();
			Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Player_setPortrait proto, string errorOrText) =>
			{
				if (proto != null && proto.RESULT == 1)
				{
					Singleton<PlayerManager>.Get().Master.Portrait_headId = defaultId;
				}
				else
				{
					Debug.LogError("Response error: " + errorOrText);
				}
			}, defaultId);
		}
		MonoSingleton<PackageExtension>.Get().InvokeLoginAction();
	}

	public static void SetDefaultBox()
	{
		if (Singleton<PlayerManager>.Get().Master.Portrait_boxId != 0)
		{
			return;
		}
		int defaultId = 0;
		List<Proto_Player_PortraitState> listPortraitState = Singleton<PlayerManager>.Get().Master.PackageSubSystem.ListPortraitState;
		for (int i = 0; i < listPortraitState.Count; i++)
		{
			GameData_Portrait data = Singleton<DataHub>.Get().GetData<GameData_Portrait>(listPortraitState.get_Item(i).id);
			if (data != null && data.type == 1)
			{
				defaultId = data.ID;
				break;
			}
		}
		if (defaultId > 0)
		{
			string url = Proto_Player_setPortrait.GetUrl();
			Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Player_setPortrait proto, string errorOrText) =>
			{
				if (proto != null && proto.RESULT == 1)
				{
					Singleton<PlayerManager>.Get().Master.Portrait_boxId = defaultId;
				}
				else
				{
					Debug.LogError("Response error: " + errorOrText);
				}
			}, defaultId);
		}
		MonoSingleton<PackageExtension>.Get().InvokeLoginAction();
	}

	public void InvokeLoginAction()
	{
		if (_queueActionPocess.Count > 0)
		{
			_queueActionPocess.Dequeue()?.Invoke();
		}
	}

	public List<VecInt2> GetEntryState()
	{
		List<VecInt2> list = new List<VecInt2>();
		for (int i = 0; i < _listExtensionEntry.Count; i++)
		{
			VecInt2 zero = VecInt2.zero;
			zero.x = _listExtensionEntry.get_Item(i).ID;
			zero.y = (_listExtensionEntry.get_Item(i).active ? 1 : 0);
			list.Add(zero);
		}
		return list;
	}

	public bool SetEntryState(int id)
	{
		bool result = false;
		for (int i = 0; i < _listExtensionEntry.Count; i++)
		{
			if (_listExtensionEntry.get_Item(i).ID == id)
			{
				_listExtensionEntry.get_Item(i).active = !_listExtensionEntry.get_Item(i).active;
				result = _listExtensionEntry.get_Item(i).active;
			}
		}
		return result;
	}

	public void Launch()
	{
		_queueActionPocess.Clear();
		for (int i = 0; i < _listExtensionEntry.Count; i++)
		{
			ExtensionEntry extensionEntry = _listExtensionEntry.get_Item(i);
			if (extensionEntry == null || !extensionEntry.active)
			{
				continue;
			}
			for (int j = 0; j < extensionEntry.listAction.Count; j++)
			{
				_queueActionPocess.Enqueue(extensionEntry.listAction.get_Item(j));
			}
			switch (extensionEntry.ID)
			{
			case 2:
				_queueActionPocess.Enqueue((Action)(() =>
				{
					WearEquip();
				}));
				break;
			case 3:
				_queueActionPocess.Enqueue((Action)(() =>
				{
					WearSuit();
				}));
				break;
			}
		}
	}
}
