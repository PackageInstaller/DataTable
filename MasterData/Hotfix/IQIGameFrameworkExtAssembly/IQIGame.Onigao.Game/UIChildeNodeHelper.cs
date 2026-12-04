using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.Game;

public class UIChildeNodeHelper
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitNodeAsync_003Ed__14<T> : IAsyncStateMachine where T : UIBaseNode, new()
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

		public UIChildeNodeHelper _003C_003E4__this;

		public string nodeAssetPath;

		public Transform nodeParent;

		private UIBaseWindow _003Cwindow_003E5__2;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIChildeNodeHelper uIChildeNodeHelper = _003C_003E4__this;
			T result2;
			try
			{
				if (num != 0)
				{
					_003Cwindow_003E5__2 = uIChildeNodeHelper.belongWindow;
					_003Cwindow_003E5__2.SetInternalUICover(isActive: true);
				}
				try
				{
					UIBaseNode value;
					UniTask<GameObject>.Awaiter awaiter;
					if (num != 0)
					{
						if (uIChildeNodeHelper.dicAssetPath2ChildNode.TryGetValue(nodeAssetPath, out value))
						{
							goto IL_01ae;
						}
						awaiter = uIChildeNodeHelper.resLoader.LoadABAssetAwait<GameObject>(nodeAssetPath).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					GameObject result = awaiter.GetResult();
					if (_003Cwindow_003E5__2 == null || uIChildeNodeHelper.belongNode == null || uIChildeNodeHelper.belongNode.transform == null)
					{
						result2 = null;
					}
					else
					{
						if (!(result == null))
						{
							Transform transform = nodeParent ?? uIChildeNodeHelper.belongNode.transform;
							GameObject gameObject;
							try
							{
								gameObject = UnityEngine.Object.Instantiate(result, transform);
							}
							catch (ArgumentNullException ex) when (ex.ParamName == "shader")
							{
								LogGame.LogError("[UIChildeNodeHelper] Instantiate failed because shader is null. nodeAssetPath:" + nodeAssetPath + ", prefab:" + result.name + ", parent:" + transform.name);
								throw;
							}
							gameObject.ResetRectTransform();
							value = uIChildeNodeHelper.InitNode<T>(gameObject);
							uIChildeNodeHelper.dicAssetPath2ChildNode.Add(nodeAssetPath, value);
							goto IL_01ae;
						}
						result2 = null;
					}
					goto end_IL_002a;
					IL_01ae:
					result2 = (T)value;
					end_IL_002a:;
				}
				finally
				{
					if (num < 0 && _003Cwindow_003E5__2 != null)
					{
						_003Cwindow_003E5__2.SetInternalUICover(isActive: false);
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cwindow_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cwindow_003E5__2 = null;
			_003C_003Et__builder.SetResult(result2);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private readonly UIBaseWindow belongWindow;

	private readonly UIBaseNode belongNode;

	private List<UIBaseNode> childList = new List<UIBaseNode>(8);

	private Dictionary<string, UIBaseNode> dicAssetPath2ChildNode = new Dictionary<string, UIBaseNode>(8);

	private bool isUpdate => belongNode.isUpdate;

	private bool isLateUpdate => belongNode.isLateUpdate;

	private ResLoader resLoader => belongWindow.resLoader;

	public UIChildeNodeHelper(UIBaseWindow belongWindow, UIBaseNode belongNode)
	{
		this.belongWindow = belongWindow;
		this.belongNode = belongNode;
	}

	public T InitNode<T>(GameObject gameObject) where T : UIBaseNode, new()
	{
		T val = new T();
		gameObject.SetActive(value: false);
		val.isUpdate = isUpdate;
		val.isLateUpdate = isLateUpdate;
		val.Init(gameObject, belongWindow, belongNode);
		AddNode(val);
		return val;
	}

	private void AddNode<T>(T obj) where T : UIBaseNode, new()
	{
		childList.Add(obj);
	}

	public void DestroyNode(UIBaseNode child)
	{
		if (!childList.Remove(child))
		{
			return;
		}
		foreach (var (key, uIBaseNode2) in dicAssetPath2ChildNode)
		{
			if (child == uIBaseNode2)
			{
				dicAssetPath2ChildNode.Remove(key);
				break;
			}
		}
		child.Dispose();
	}

	[AsyncStateMachine(typeof(_003CInitNodeAsync_003Ed__14<>))]
	public UniTask<T> InitNodeAsync<T>(string nodeAssetPath, Transform nodeParent = null) where T : UIBaseNode, new()
	{
		_003CInitNodeAsync_003Ed__14<T> stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<T>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.nodeAssetPath = nodeAssetPath;
		stateMachine.nodeParent = nodeParent;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void TryShowAfterActive()
	{
		foreach (UIBaseNode child in childList)
		{
			if (child.showFollowParent && child.isActive)
			{
				child.ShowAfterActive();
			}
		}
	}

	public void TryHide()
	{
		List<UIBaseNode> list = ListPool<UIBaseNode>.Get();
		list.AddRange(childList);
		foreach (UIBaseNode item in list)
		{
			if (item.showFollowParent)
			{
				item.HideAfterDeactive();
			}
			else
			{
				item.Hide();
			}
		}
		ListPool<UIBaseNode>.Put(list);
	}

	public void LateUpdate()
	{
		for (int num = childList.Count - 1; num >= 0; num--)
		{
			UIBaseNode uIBaseNode = childList.get_Item(num);
			if (uIBaseNode.isLateUpdate)
			{
				uIBaseNode.LateUpdate();
			}
		}
	}

	public void Update(float dt, float unscaledDt)
	{
		for (int num = childList.Count - 1; num >= 0; num--)
		{
			UIBaseNode uIBaseNode = childList.get_Item(num);
			if (uIBaseNode.isUpdate)
			{
				uIBaseNode.Update(dt, unscaledDt);
			}
		}
	}

	public void Dispose()
	{
		dicAssetPath2ChildNode.Clear();
		ClearNode();
	}

	private void ClearNode()
	{
		for (int num = childList.Count - 1; num >= 0; num--)
		{
			childList.get_Item(num).Dispose();
		}
		childList.Clear();
	}
}
