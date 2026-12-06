using System;
using System.Collections.Generic;
using System.Threading;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding;

internal class GraphUpdateProcessor
{
	private enum GraphUpdateOrder
	{
		GraphUpdate,
		FloodFill
	}

	private struct GUOSingle
	{
		public GraphUpdateOrder order;

		public IUpdatableGraph graph;

		public GraphUpdateObject obj;
	}

	private readonly AstarPath astar;

	private Thread graphUpdateThread;

	private bool anyGraphUpdateInProgress;

	private readonly Queue<GraphUpdateObject> graphUpdateQueue = new Queue<GraphUpdateObject>();

	private readonly Queue<GUOSingle> graphUpdateQueueAsync = new Queue<GUOSingle>();

	private readonly Queue<GUOSingle> graphUpdateQueuePost = new Queue<GUOSingle>();

	private readonly Queue<GUOSingle> graphUpdateQueueRegular = new Queue<GUOSingle>();

	private readonly ManualResetEvent asyncGraphUpdatesComplete = new ManualResetEvent(initialState: true);

	private readonly AutoResetEvent graphUpdateAsyncEvent = new AutoResetEvent(initialState: false);

	private readonly AutoResetEvent exitAsyncThread = new AutoResetEvent(initialState: false);

	private uint lastUniqueAreaIndex;

	public bool IsAnyGraphUpdateQueued => graphUpdateQueue.Count > 0;

	public bool IsAnyGraphUpdateInProgress => anyGraphUpdateInProgress;

	public event Action OnGraphsUpdated;

	public GraphUpdateProcessor(AstarPath astar)
	{
		this.astar = astar;
	}

	public AstarWorkItem GetWorkItem()
	{
		return new AstarWorkItem(QueueGraphUpdatesInternal, ProcessGraphUpdates);
	}

	public void EnableMultithreading()
	{
		if (graphUpdateThread == null || !graphUpdateThread.IsAlive)
		{
			graphUpdateThread = new Thread(ProcessGraphUpdatesAsync);
			graphUpdateThread.IsBackground = true;
			graphUpdateThread.Priority = System.Threading.ThreadPriority.Lowest;
			graphUpdateThread.Start();
		}
	}

	public void DisableMultithreading()
	{
		if (graphUpdateThread != null && graphUpdateThread.IsAlive)
		{
			exitAsyncThread.Set();
			if (!graphUpdateThread.Join(5000))
			{
				Debug.LogError("Graph update thread did not exit in 5 seconds");
			}
			graphUpdateThread = null;
		}
	}

	public void AddToQueue(GraphUpdateObject ob)
	{
		graphUpdateQueue.Enqueue(ob);
	}

	private void QueueGraphUpdatesInternal()
	{
		bool flag = false;
		while (graphUpdateQueue.Count > 0)
		{
			GraphUpdateObject graphUpdateObject = graphUpdateQueue.Dequeue();
			if (graphUpdateObject.requiresFloodFill)
			{
				flag = true;
			}
			foreach (IUpdatableGraph updateableGraph in astar.data.GetUpdateableGraphs())
			{
				NavGraph graph = updateableGraph as NavGraph;
				if (graphUpdateObject.nnConstraint == null || graphUpdateObject.nnConstraint.SuitableGraph(astar.data.GetGraphIndex(graph), graph))
				{
					GUOSingle gUOSingle = new GUOSingle
					{
						order = GraphUpdateOrder.GraphUpdate,
						obj = graphUpdateObject,
						graph = updateableGraph
					};
					graphUpdateQueueRegular.Enqueue(gUOSingle);
				}
			}
		}
		if (flag)
		{
			GUOSingle gUOSingle2 = new GUOSingle
			{
				order = GraphUpdateOrder.FloodFill
			};
			graphUpdateQueueRegular.Enqueue(gUOSingle2);
		}
		GraphModifier.TriggerEvent(GraphModifier.EventType.PreUpdate);
		anyGraphUpdateInProgress = true;
	}

	private bool ProcessGraphUpdates(bool force)
	{
		if (force)
		{
			asyncGraphUpdatesComplete.WaitOne();
		}
		else if (!asyncGraphUpdatesComplete.WaitOne(0))
		{
			return false;
		}
		ProcessPostUpdates();
		if (!ProcessRegularUpdates(force))
		{
			return false;
		}
		GraphModifier.TriggerEvent(GraphModifier.EventType.PostUpdate);
		if (OnGraphsUpdated != null)
		{
			OnGraphsUpdated();
		}
		anyGraphUpdateInProgress = false;
		return true;
	}

	private bool ProcessRegularUpdates(bool force)
	{
		while (graphUpdateQueueRegular.Count > 0)
		{
			GUOSingle gUOSingle = graphUpdateQueueRegular.Peek();
			GraphUpdateThreading graphUpdateThreading = ((gUOSingle.order == GraphUpdateOrder.FloodFill) ? GraphUpdateThreading.SeparateThread : gUOSingle.graph.CanUpdateAsync(gUOSingle.obj));
			if (force || !Application.isPlaying || graphUpdateThread == null || !graphUpdateThread.IsAlive)
			{
				graphUpdateThreading &= (GraphUpdateThreading)(-2);
			}
			if ((graphUpdateThreading & GraphUpdateThreading.UnityInit) != 0)
			{
				if (StartAsyncUpdatesIfQueued())
				{
					return false;
				}
				gUOSingle.graph.UpdateAreaInit(gUOSingle.obj);
			}
			if ((graphUpdateThreading & GraphUpdateThreading.SeparateThread) != 0)
			{
				graphUpdateQueueRegular.Dequeue();
				graphUpdateQueueAsync.Enqueue(gUOSingle);
				if ((graphUpdateThreading & GraphUpdateThreading.UnityPost) != 0 && StartAsyncUpdatesIfQueued())
				{
					return false;
				}
				continue;
			}
			if (StartAsyncUpdatesIfQueued())
			{
				return false;
			}
			graphUpdateQueueRegular.Dequeue();
			if (gUOSingle.order == GraphUpdateOrder.FloodFill)
			{
				FloodFill();
			}
			else
			{
				try
				{
					gUOSingle.graph.UpdateArea(gUOSingle.obj);
				}
				catch (Exception ex)
				{
					Debug.LogError("Error while updating graphs\n" + ex);
				}
			}
			if ((graphUpdateThreading & GraphUpdateThreading.UnityPost) != 0)
			{
				gUOSingle.graph.UpdateAreaPost(gUOSingle.obj);
			}
		}
		if (StartAsyncUpdatesIfQueued())
		{
			return false;
		}
		return true;
	}

	private bool StartAsyncUpdatesIfQueued()
	{
		if (graphUpdateQueueAsync.Count > 0)
		{
			asyncGraphUpdatesComplete.Reset();
			graphUpdateAsyncEvent.Set();
			return true;
		}
		return false;
	}

	private void ProcessPostUpdates()
	{
		while (graphUpdateQueuePost.Count > 0)
		{
			GUOSingle gUOSingle = graphUpdateQueuePost.Dequeue();
			if ((gUOSingle.graph.CanUpdateAsync(gUOSingle.obj) & GraphUpdateThreading.UnityPost) != 0)
			{
				try
				{
					gUOSingle.graph.UpdateAreaPost(gUOSingle.obj);
				}
				catch (Exception ex)
				{
					Debug.LogError("Error while updating graphs (post step)\n" + ex);
				}
			}
		}
	}

	private void ProcessGraphUpdatesAsync()
	{
		AutoResetEvent[] array = new AutoResetEvent[2] { graphUpdateAsyncEvent, exitAsyncThread };
		while (true)
		{
			WaitHandle[] waitHandles = array;
			if (WaitHandle.WaitAny(waitHandles) == 1)
			{
				break;
			}
			while (graphUpdateQueueAsync.Count > 0)
			{
				GUOSingle gUOSingle = graphUpdateQueueAsync.Dequeue();
				try
				{
					if (gUOSingle.order == GraphUpdateOrder.GraphUpdate)
					{
						gUOSingle.graph.UpdateArea(gUOSingle.obj);
						graphUpdateQueuePost.Enqueue(gUOSingle);
						continue;
					}
					if (gUOSingle.order == GraphUpdateOrder.FloodFill)
					{
						FloodFill();
						continue;
					}
					throw new NotSupportedException(gUOSingle.order.ToString() ?? "");
				}
				catch (Exception ex)
				{
					Debug.LogError("Exception while updating graphs:\n" + ex);
				}
			}
			asyncGraphUpdatesComplete.Set();
		}
		graphUpdateQueueAsync.Clear();
		asyncGraphUpdatesComplete.Set();
	}

	public void FloodFill(GraphNode seed)
	{
		FloodFill(seed, lastUniqueAreaIndex + 1);
		lastUniqueAreaIndex++;
	}

	public void FloodFill(GraphNode seed, uint area)
	{
		if (area > 131071)
		{
			Debug.LogError("Too high area index - The maximum area index is " + 131071u);
			return;
		}
		if (area < 0)
		{
			Debug.LogError("Too low area index - The minimum area index is 0");
			return;
		}
		Stack<GraphNode> val = StackPool<GraphNode>.Claim();
		val.Push(seed);
		seed.Area = area;
		while (val.Count > 0)
		{
			val.Pop().FloodFill(val, area);
		}
		StackPool<GraphNode>.Release(val);
	}

	public void FloodFill()
	{
		NavGraph[] graphs = astar.graphs;
		if (graphs == null)
		{
			return;
		}
		for (int i = 0; i < graphs.Length; i++)
		{
			graphs[i]?.GetNodes((GraphNode node) =>
			{
				node.Area = 0u;
			});
		}
		lastUniqueAreaIndex = 0u;
		uint area = 0u;
		int forcedSmallAreas = 0;
		Stack<GraphNode> stack = StackPool<GraphNode>.Claim();
		for (int num = 0; num < graphs.Length; num++)
		{
			graphs[num]?.GetNodes((GraphNode node) =>
			{
				if (node.Walkable && node.Area == 0)
				{
					area++;
					uint num2 = area;
					if (area > 131071)
					{
						area--;
						num2 = area;
						if (forcedSmallAreas == 0)
						{
							forcedSmallAreas = 1;
						}
						forcedSmallAreas++;
					}
					stack.Clear();
					stack.Push(node);
					int num3 = 1;
					node.Area = num2;
					while (stack.Count > 0)
					{
						num3++;
						stack.Pop().FloodFill(stack, num2);
					}
				}
			});
		}
		lastUniqueAreaIndex = area;
		if (forcedSmallAreas > 0)
		{
			Debug.LogError(forcedSmallAreas + " areas had to share IDs. This usually doesn't affect pathfinding in any significant way (you might get 'Searched whole area but could not find target' as a reason for path failure) however some path requests may take longer to calculate (specifically those that fail with the 'Searched whole area' error).The maximum number of areas is " + 131071u + ".");
		}
		StackPool<GraphNode>.Release(stack);
	}
}
