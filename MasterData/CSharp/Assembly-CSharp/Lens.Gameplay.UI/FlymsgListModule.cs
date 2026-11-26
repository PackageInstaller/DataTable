using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public abstract class FlymsgListModule<TCell, TMsg> : FlymsgModule where TCell : UIEntity, IFlymsgListCell<TMsg>
{
	private List<TMsg> msgs;

	protected ListComponent<TCell> children;

	protected GameObject source;

	public override void Created()
	{
		base.Created();
		children = new ListComponent<TCell>();
		msgs = new List<TMsg>();
	}

	public override void OnClose()
	{
		base.OnClose();
		if (children.Count > 0)
		{
			MJLog.LogError("FlymsgListModule: Children Leak => {0}, {1}", name, children.Count);
			for (int num = children.Count - 1; num >= 0; num--)
			{
				children.Despawn(num);
			}
		}
		children.Clear();
		msgs.Clear();
	}

	protected sealed override void SetData(object data)
	{
		if (data is TMsg val)
		{
			msgs.Add(val);
			TCell val2 = children.Spawn(Object.Instantiate(source, gameObject.transform));
			val2.OnNext = OnNextChild;
			val2.OnEnd = OnEndChild;
			SetData(val2, val);
			val2.Show(val);
		}
	}

	protected virtual void SetData(TCell cell, TMsg msg)
	{
	}

	public override bool OnPause()
	{
		bool result = false;
		if (ShouldEnqueueOnPause())
		{
			for (int i = 0; i < msgs.Count; i++)
			{
				AzurWorld.FlymsgManager.ReturnToQueue(uuid, name, msgs.get_Item(i));
				result = true;
			}
		}
		for (int num = children.Count - 1; num >= 0; num--)
		{
			children.Despawn(num);
		}
		msgs.Clear();
		children.Clear();
		return result;
	}

	protected virtual void OnNextChild()
	{
		object obj = AzurWorld.FlymsgManager.PopFlymsg(name);
		if (obj != null)
		{
			SetData(obj);
		}
	}

	private void OnEndChild()
	{
		if (children.Count > 0)
		{
			children.Despawn(0);
		}
		if (msgs.Count > 0)
		{
			msgs.RemoveAt(0);
			if (msgs.Count == 0)
			{
				CloseFlymsg();
			}
		}
	}
}
