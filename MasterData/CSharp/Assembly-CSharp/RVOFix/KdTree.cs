using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;

namespace RVOFix;

internal class KdTree
{
	public struct AgentTreeNode
	{
		internal int begin_;

		internal int end_;

		internal int left_;

		internal int right_;

		internal MyFloat maxX_;

		internal MyFloat maxY_;

		internal MyFloat minX_;

		internal MyFloat minY_;
	}

	private struct FloatPair
	{
		private MyFloat a_;

		private MyFloat b_;

		internal FloatPair(MyFloat a, MyFloat b)
		{
			a_ = a;
			b_ = b;
		}

		public static bool operator <(FloatPair pair1, FloatPair pair2)
		{
			if (!(pair1.a_ < pair2.a_))
			{
				if (!(pair2.a_ < pair1.a_))
				{
					return pair1.b_ < pair2.b_;
				}
				return false;
			}
			return true;
		}

		public static bool operator <=(FloatPair pair1, FloatPair pair2)
		{
			if (!(pair1.a_ == pair2.a_) || !(pair1.b_ == pair2.b_))
			{
				return pair1 < pair2;
			}
			return true;
		}

		public static bool operator >(FloatPair pair1, FloatPair pair2)
		{
			return !(pair1 <= pair2);
		}

		public static bool operator >=(FloatPair pair1, FloatPair pair2)
		{
			return !(pair1 < pair2);
		}
	}

	public class ObstacleTreeNode
	{
		internal Obstacle obstacle_;

		internal ObstacleTreeNode left_;

		internal ObstacleTreeNode right_;
	}

	private const int MAX_LEAF_SIZE = 10;

	private Agent[] agents_;

	private AgentTreeNode[] agentTree_;

	private ObstacleTreeNode obstacleTree_;

	private ObstacleTreeNode[] obstacleTreeNodes_;

	public Agent[] GetAgents()
	{
		return agents_;
	}

	public AgentTreeNode[] GetAgentTree()
	{
		return agentTree_;
	}

	public ObstacleTreeNode GetObstacleTree()
	{
		return obstacleTree_;
	}

	public ObstacleTreeNode[] GetObstacleTreeNodes()
	{
		return obstacleTreeNodes_;
	}

	internal void buildAgentTree()
	{
		if (agents_ == null || agents_.Length != Simulator.Instance.agents_.Count)
		{
			agents_ = new Agent[Simulator.Instance.agents_.Count];
			for (int i = 0; i < agents_.Length; i++)
			{
				agents_[i] = Simulator.Instance.agents_.get_Item(i);
			}
			agentTree_ = new AgentTreeNode[2 * agents_.Length];
			for (int j = 0; j < agentTree_.Length; j++)
			{
				agentTree_[j] = default;
			}
		}
		if (agents_.Length != 0)
		{
			buildAgentTreeRecursive(0, agents_.Length, 0);
		}
	}

	internal void buildObstacleTree()
	{
		obstacleTree_ = new ObstacleTreeNode();
		IList<Obstacle> list = new List<Obstacle>(Simulator.Instance.obstacles_.Count);
		for (int i = 0; i < Simulator.Instance.obstacles_.Count; i++)
		{
			list.Add(Simulator.Instance.obstacles_.get_Item(i));
		}
		obstacleTreeNodes_ = null;
		obstacleTree_ = buildObstacleTreeRecursive(list);
	}

	internal void computeAgentNeighbors(Agent agent, ref MyFloat rangeSq)
	{
		queryAgentTreeRecursive(agent, ref rangeSq, 0);
	}

	internal void computeObstacleNeighbors(Agent agent, MyFloat rangeSq)
	{
		queryObstacleTreeRecursive(agent, rangeSq, obstacleTree_);
	}

	internal bool queryVisibility(Vector2 q1, Vector2 q2, MyFloat radius)
	{
		return queryVisibilityRecursive(q1, q2, radius, obstacleTree_);
	}

	private void buildAgentTreeRecursive(int begin, int end, int node)
	{
		agentTree_[node].begin_ = begin;
		agentTree_[node].end_ = end;
		agentTree_[node].minX_ = (agentTree_[node].maxX_ = agents_[begin].position_.x_);
		agentTree_[node].minY_ = (agentTree_[node].maxY_ = agents_[begin].position_.y_);
		for (int i = begin + 1; i < end; i++)
		{
			agentTree_[node].maxX_ = MyMath.Max(agentTree_[node].maxX_, agents_[i].position_.x_);
			agentTree_[node].minX_ = MyMath.Min(agentTree_[node].minX_, agents_[i].position_.x_);
			agentTree_[node].maxY_ = MyMath.Max(agentTree_[node].maxY_, agents_[i].position_.y_);
			agentTree_[node].minY_ = MyMath.Min(agentTree_[node].minY_, agents_[i].position_.y_);
		}
		if (end - begin <= 10)
		{
			return;
		}
		bool flag = agentTree_[node].maxX_ - agentTree_[node].minX_ > agentTree_[node].maxY_ - agentTree_[node].minY_;
		MyFloat myFloat = MyFloat.Half * (flag ? (agentTree_[node].maxX_ + agentTree_[node].minX_) : (agentTree_[node].maxY_ + agentTree_[node].minY_));
		int j = begin;
		int num = end;
		while (j < num)
		{
			for (; j < num && (flag ? agents_[j].position_.x_ : agents_[j].position_.y_) < myFloat; j++)
			{
			}
			while (num > j && (flag ? agents_[num - 1].position_.x_ : agents_[num - 1].position_.y_) >= myFloat)
			{
				num--;
			}
			if (j < num)
			{
				Agent agent = agents_[j];
				agents_[j] = agents_[num - 1];
				agents_[num - 1] = agent;
				j++;
				num--;
			}
		}
		int num2 = j - begin;
		if (num2 == 0)
		{
			num2++;
			j++;
			num++;
		}
		agentTree_[node].left_ = node + 1;
		agentTree_[node].right_ = node + 2 * num2;
		buildAgentTreeRecursive(begin, j, agentTree_[node].left_);
		buildAgentTreeRecursive(j, end, agentTree_[node].right_);
	}

	private ObstacleTreeNode buildObstacleTreeRecursive(IList<Obstacle> obstacles)
	{
		if (obstacles.Count == 0)
		{
			return null;
		}
		ObstacleTreeNode obstacleTreeNode = new ObstacleTreeNode();
		int num = 0;
		int num2 = obstacles.Count;
		int num3 = obstacles.Count;
		for (int i = 0; i < obstacles.Count; i++)
		{
			int num4 = 0;
			int num5 = 0;
			Obstacle obstacle = obstacles.get_Item(i);
			Obstacle next_ = obstacle.next_;
			for (int j = 0; j < obstacles.Count; j++)
			{
				if (i != j)
				{
					Obstacle obstacle2 = obstacles.get_Item(j);
					Obstacle next_2 = obstacle2.next_;
					MyFloat myFloat = RVOMath.leftOf(obstacle.point_, next_.point_, obstacle2.point_);
					MyFloat myFloat2 = RVOMath.leftOf(obstacle.point_, next_.point_, next_2.point_);
					if (myFloat >= -MyFloat.RVO_EPSILON && myFloat2 >= -MyFloat.RVO_EPSILON)
					{
						num4++;
					}
					else if (myFloat <= MyFloat.RVO_EPSILON && myFloat2 <= MyFloat.RVO_EPSILON)
					{
						num5++;
					}
					else
					{
						num4++;
						num5++;
					}
					if (new FloatPair(MyMath.Max(num4, num5), MyMath.Min(num4, num5)) >= new FloatPair(MyMath.Max(num2, num3), MyMath.Min(num2, num3)))
					{
						break;
					}
				}
			}
			if (new FloatPair(MyMath.Max(num4, num5), MyMath.Min(num4, num5)) < new FloatPair(MyMath.Max(num2, num3), MyMath.Min(num2, num3)))
			{
				num2 = num4;
				num3 = num5;
				num = i;
			}
		}
		IList<Obstacle> list = new List<Obstacle>(num2);
		for (int k = 0; k < num2; k++)
		{
			list.Add(null);
		}
		IList<Obstacle> list2 = new List<Obstacle>(num3);
		for (int l = 0; l < num3; l++)
		{
			list2.Add(null);
		}
		int num6 = 0;
		int num7 = 0;
		int num8 = num;
		Obstacle obstacle3 = obstacles.get_Item(num8);
		Obstacle next_3 = obstacle3.next_;
		for (int m = 0; m < obstacles.Count; m++)
		{
			if (num8 == m)
			{
				continue;
			}
			Obstacle obstacle4 = obstacles.get_Item(m);
			Obstacle next_4 = obstacle4.next_;
			MyFloat myFloat3 = RVOMath.leftOf(obstacle3.point_, next_3.point_, obstacle4.point_);
			MyFloat myFloat4 = RVOMath.leftOf(obstacle3.point_, next_3.point_, next_4.point_);
			if (myFloat3 >= -MyFloat.RVO_EPSILON && myFloat4 >= -MyFloat.RVO_EPSILON)
			{
				list.set_Item(num6++, obstacles.get_Item(m));
				continue;
			}
			if (myFloat3 <= MyFloat.RVO_EPSILON && myFloat4 <= MyFloat.RVO_EPSILON)
			{
				list2.set_Item(num7++, obstacles.get_Item(m));
				continue;
			}
			MyFloat myFloat5 = RVOMath.det(next_3.point_ - obstacle3.point_, obstacle4.point_ - obstacle3.point_) / RVOMath.det(next_3.point_ - obstacle3.point_, obstacle4.point_ - next_4.point_);
			Vector2 point_ = obstacle4.point_ + myFloat5 * (next_4.point_ - obstacle4.point_);
			Obstacle obstacle5 = new Obstacle();
			obstacle5.point_ = point_;
			obstacle5.previous_ = obstacle4;
			obstacle5.next_ = next_4;
			obstacle5.convex_ = true;
			obstacle5.direction_ = obstacle4.direction_;
			obstacle5.id_ = Simulator.Instance.GetObstacleId();
			Simulator.Instance.obstacles_.Add(obstacle5);
			obstacle4.next_ = obstacle5;
			next_4.previous_ = obstacle5;
			if (myFloat3 > MyFloat.Zero)
			{
				list.set_Item(num6++, obstacle4);
				list2.set_Item(num7++, obstacle5);
			}
			else
			{
				list2.set_Item(num7++, obstacle4);
				list.set_Item(num6++, obstacle5);
			}
		}
		obstacleTreeNode.obstacle_ = obstacle3;
		obstacleTreeNode.left_ = buildObstacleTreeRecursive(list);
		obstacleTreeNode.right_ = buildObstacleTreeRecursive(list2);
		if (obstacleTreeNodes_ == null)
		{
			obstacleTreeNodes_ = new ObstacleTreeNode[Simulator.Instance.obstacles_.Count + 1];
		}
		if (obstacleTreeNodes_.Length != Simulator.Instance.obstacles_.Count + 1)
		{
			Array.Resize(ref obstacleTreeNodes_, Simulator.Instance.obstacles_.Count + 1);
		}
		obstacleTreeNodes_[obstacle3.id_] = obstacleTreeNode;
		return obstacleTreeNode;
	}

	private void queryAgentTreeRecursive(Agent agent, ref MyFloat rangeSq, int node)
	{
		if (agentTree_[node].end_ - agentTree_[node].begin_ <= 10)
		{
			for (int i = agentTree_[node].begin_; i < agentTree_[node].end_; i++)
			{
				agent.insertAgentNeighbor(agents_[i], ref rangeSq);
			}
			return;
		}
		MyFloat myFloat = RVOMath.sqr(MyMath.Max(MyFloat.Zero, agentTree_[agentTree_[node].left_].minX_ - agent.position_.x_)) + RVOMath.sqr(MyMath.Max(MyFloat.Zero, agent.position_.x_ - agentTree_[agentTree_[node].left_].maxX_)) + RVOMath.sqr(MyMath.Max(MyFloat.Zero, agentTree_[agentTree_[node].left_].minY_ - agent.position_.y_)) + RVOMath.sqr(MyMath.Max(MyFloat.Zero, agent.position_.y_ - agentTree_[agentTree_[node].left_].maxY_));
		MyFloat myFloat2 = RVOMath.sqr(MyMath.Max(MyFloat.Zero, agentTree_[agentTree_[node].right_].minX_ - agent.position_.x_)) + RVOMath.sqr(MyMath.Max(MyFloat.Zero, agent.position_.x_ - agentTree_[agentTree_[node].right_].maxX_)) + RVOMath.sqr(MyMath.Max(MyFloat.Zero, agentTree_[agentTree_[node].right_].minY_ - agent.position_.y_)) + RVOMath.sqr(MyMath.Max(MyFloat.Zero, agent.position_.y_ - agentTree_[agentTree_[node].right_].maxY_));
		if (myFloat < myFloat2)
		{
			if (myFloat < rangeSq)
			{
				queryAgentTreeRecursive(agent, ref rangeSq, agentTree_[node].left_);
				if (myFloat2 < rangeSq)
				{
					queryAgentTreeRecursive(agent, ref rangeSq, agentTree_[node].right_);
				}
			}
		}
		else if (myFloat2 < rangeSq)
		{
			queryAgentTreeRecursive(agent, ref rangeSq, agentTree_[node].right_);
			if (myFloat < rangeSq)
			{
				queryAgentTreeRecursive(agent, ref rangeSq, agentTree_[node].left_);
			}
		}
	}

	private void queryObstacleTreeRecursive(Agent agent, MyFloat rangeSq, ObstacleTreeNode node)
	{
		if (node == null)
		{
			return;
		}
		Obstacle obstacle_ = node.obstacle_;
		Obstacle next_ = obstacle_.next_;
		MyFloat myFloat = RVOMath.leftOf(obstacle_.point_, next_.point_, agent.position_);
		queryObstacleTreeRecursive(agent, rangeSq, (myFloat >= MyFloat.Zero) ? node.left_ : node.right_);
		if (RVOMath.sqr(myFloat) / RVOMath.absSq(next_.point_ - obstacle_.point_) < rangeSq)
		{
			if (myFloat < MyFloat.Zero)
			{
				agent.insertObstacleNeighbor(node.obstacle_, rangeSq);
			}
			queryObstacleTreeRecursive(agent, rangeSq, (myFloat >= MyFloat.Zero) ? node.right_ : node.left_);
		}
	}

	private bool queryVisibilityRecursive(Vector2 q1, Vector2 q2, MyFloat radius, ObstacleTreeNode node)
	{
		if (node == null)
		{
			return true;
		}
		Obstacle obstacle_ = node.obstacle_;
		Obstacle next_ = obstacle_.next_;
		MyFloat myFloat = RVOMath.leftOf(obstacle_.point_, next_.point_, q1);
		MyFloat myFloat2 = RVOMath.leftOf(obstacle_.point_, next_.point_, q2);
		MyFloat myFloat3 = MyFloat.One / RVOMath.absSq(next_.point_ - obstacle_.point_);
		if (myFloat >= MyFloat.Zero && myFloat2 >= MyFloat.Zero)
		{
			if (queryVisibilityRecursive(q1, q2, radius, node.left_))
			{
				if (!(RVOMath.sqr(myFloat) * myFloat3 >= RVOMath.sqr(radius)) || !(RVOMath.sqr(myFloat2) * myFloat3 >= RVOMath.sqr(radius)))
				{
					return queryVisibilityRecursive(q1, q2, radius, node.right_);
				}
				return true;
			}
			return false;
		}
		if (myFloat <= MyFloat.Zero && myFloat2 <= MyFloat.Zero)
		{
			if (queryVisibilityRecursive(q1, q2, radius, node.right_))
			{
				if (!(RVOMath.sqr(myFloat) * myFloat3 >= RVOMath.sqr(radius)) || !(RVOMath.sqr(myFloat2) * myFloat3 >= RVOMath.sqr(radius)))
				{
					return queryVisibilityRecursive(q1, q2, radius, node.left_);
				}
				return true;
			}
			return false;
		}
		if (myFloat >= MyFloat.Zero && myFloat2 <= MyFloat.Zero)
		{
			if (queryVisibilityRecursive(q1, q2, radius, node.left_))
			{
				return queryVisibilityRecursive(q1, q2, radius, node.right_);
			}
			return false;
		}
		MyFloat myFloat4 = RVOMath.leftOf(q1, q2, obstacle_.point_);
		MyFloat myFloat5 = RVOMath.leftOf(q1, q2, next_.point_);
		MyFloat myFloat6 = MyFloat.One / RVOMath.absSq(q2 - q1);
		if (myFloat4 * myFloat5 >= 0f && RVOMath.sqr(myFloat4) * myFloat6 > RVOMath.sqr(radius) && RVOMath.sqr(myFloat5) * myFloat6 > RVOMath.sqr(radius) && queryVisibilityRecursive(q1, q2, radius, node.left_))
		{
			return queryVisibilityRecursive(q1, q2, radius, node.right_);
		}
		return false;
	}
}
