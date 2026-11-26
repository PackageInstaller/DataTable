using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;

namespace RVOFix;

internal class Agent
{
	private static bool msDirectionOpt;

	internal IList<KeyValuePair<MyFloat, Agent>> agentNeighbors_ = new List<KeyValuePair<MyFloat, Agent>>(10);

	internal IList<KeyValuePair<MyFloat, Obstacle>> obstacleNeighbors_ = new List<KeyValuePair<MyFloat, Obstacle>>();

	internal IList<Line> orcaLines_ = new List<Line>(10);

	internal IList<Line> cacheLinearList = new List<Line>();

	internal Vector2 position_;

	internal Vector2 prefVelocity_;

	internal Vector2 velocity_;

	internal int id_;

	internal int maxNeighbors_;

	internal MyFloat maxSpeed_ = MyFloat.Zero;

	internal MyFloat neighborDist_ = MyFloat.Zero;

	internal MyFloat radius_ = MyFloat.Zero;

	internal MyFloat timeHorizon_ = MyFloat.Zero;

	internal MyFloat timeHorizonObst_ = MyFloat.Zero;

	internal bool enable_ = true;

	internal MyFloat mass_ = MyFloat.One;

	internal Vector2 newVelocity_;

	internal float detalTime;

	internal void computeNeighbors()
	{
		obstacleNeighbors_.Clear();
		MyFloat rangeSq = RVOMath.sqr(timeHorizonObst_ * maxSpeed_ + radius_);
		Simulator.Instance.kdTree_.computeObstacleNeighbors(this, rangeSq);
		agentNeighbors_.Clear();
		if (maxNeighbors_ > 0)
		{
			rangeSq = RVOMath.sqr(neighborDist_);
			Simulator.Instance.kdTree_.computeAgentNeighbors(this, ref rangeSq);
		}
	}

	internal void computeNewVelocity()
	{
		orcaLines_.Clear();
		MyFloat myFloat = MyFloat.One / timeHorizonObst_;
		Line item = default;
		for (int i = 0; i < obstacleNeighbors_.Count; i++)
		{
			Obstacle obstacle = obstacleNeighbors_.get_Item(i).Value;
			Obstacle obstacle2 = obstacle.next_;
			Vector2 vector = obstacle.point_ - position_;
			Vector2 vector2 = obstacle2.point_ - position_;
			bool flag = false;
			for (int j = 0; j < orcaLines_.Count; j++)
			{
				if (RVOMath.det(myFloat * vector - orcaLines_.get_Item(j).point, orcaLines_.get_Item(j).direction) - myFloat * radius_ >= -MyFloat.RVO_EPSILON && RVOMath.det(myFloat * vector2 - orcaLines_.get_Item(j).point, orcaLines_.get_Item(j).direction) - myFloat * radius_ >= -MyFloat.RVO_EPSILON)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				continue;
			}
			MyFloat myFloat2 = RVOMath.absSq(vector);
			MyFloat myFloat3 = RVOMath.absSq(vector2);
			MyFloat myFloat4 = RVOMath.sqr(radius_);
			Vector2 vector3 = obstacle2.point_ - obstacle.point_;
			MyFloat myFloat5 = -vector * vector3 / RVOMath.absSq(vector3);
			MyFloat myFloat6 = RVOMath.absSq(-vector - myFloat5 * vector3);
			if (myFloat5 < MyFloat.Zero && myFloat2 <= myFloat4)
			{
				if (obstacle.convex_)
				{
					item.point = new Vector2(MyFloat.Zero, MyFloat.Zero);
					item.direction = RVOMath.normalize(new Vector2(-vector.y(), vector.x()));
					orcaLines_.Add(item);
				}
				continue;
			}
			if (myFloat5 > MyFloat.One && myFloat3 <= myFloat4)
			{
				if (obstacle2.convex_ && RVOMath.det(vector2, obstacle2.direction_) >= MyFloat.Zero)
				{
					item.point = new Vector2(MyFloat.Zero, MyFloat.Zero);
					item.direction = RVOMath.normalize(new Vector2(-vector2.y(), vector2.x()));
					orcaLines_.Add(item);
				}
				continue;
			}
			if (myFloat5 >= MyFloat.Zero && myFloat5 < MyFloat.One && myFloat6 <= myFloat4)
			{
				item.point = new Vector2(MyFloat.Zero, MyFloat.Zero);
				item.direction = -obstacle.direction_;
				orcaLines_.Add(item);
				continue;
			}
			Vector2 vector4;
			Vector2 vector5;
			if (myFloat5 < MyFloat.Zero && myFloat6 <= myFloat4)
			{
				if (!obstacle.convex_)
				{
					continue;
				}
				obstacle2 = obstacle;
				MyFloat myFloat7 = RVOMath.sqrt(myFloat2 - myFloat4);
				vector4 = new Vector2(vector.x() * myFloat7 - vector.y() * radius_, vector.x() * radius_ + vector.y() * myFloat7) / myFloat2;
				vector5 = new Vector2(vector.x() * myFloat7 + vector.y() * radius_, -vector.x() * radius_ + vector.y() * myFloat7) / myFloat2;
			}
			else if (myFloat5 > MyFloat.One && myFloat6 <= myFloat4)
			{
				if (!obstacle2.convex_)
				{
					continue;
				}
				obstacle = obstacle2;
				MyFloat myFloat8 = RVOMath.sqrt(myFloat3 - myFloat4);
				vector4 = new Vector2(vector2.x() * myFloat8 - vector2.y() * radius_, vector2.x() * radius_ + vector2.y() * myFloat8) / myFloat3;
				vector5 = new Vector2(vector2.x() * myFloat8 + vector2.y() * radius_, -vector2.x() * radius_ + vector2.y() * myFloat8) / myFloat3;
			}
			else
			{
				if (obstacle.convex_)
				{
					MyFloat myFloat9 = RVOMath.sqrt(myFloat2 - myFloat4);
					vector4 = new Vector2(vector.x() * myFloat9 - vector.y() * radius_, vector.x() * radius_ + vector.y() * myFloat9) / myFloat2;
				}
				else
				{
					vector4 = -obstacle.direction_;
				}
				if (obstacle2.convex_)
				{
					MyFloat myFloat10 = RVOMath.sqrt(myFloat3 - myFloat4);
					vector5 = new Vector2(vector2.x() * myFloat10 + vector2.y() * radius_, -vector2.x() * radius_ + vector2.y() * myFloat10) / myFloat3;
				}
				else
				{
					vector5 = obstacle.direction_;
				}
			}
			Obstacle previous_ = obstacle.previous_;
			bool flag2 = false;
			bool flag3 = false;
			if (obstacle.convex_ && RVOMath.det(vector4, -previous_.direction_) >= MyFloat.Zero)
			{
				vector4 = -previous_.direction_;
				flag2 = true;
			}
			if (obstacle2.convex_ && RVOMath.det(vector5, obstacle2.direction_) <= MyFloat.Zero)
			{
				vector5 = obstacle2.direction_;
				flag3 = true;
			}
			Vector2 vector6 = myFloat * (obstacle.point_ - position_);
			Vector2 vector7 = myFloat * (obstacle2.point_ - position_);
			Vector2 vector8 = vector7 - vector6;
			MyFloat myFloat11 = ((obstacle == obstacle2) ? MyFloat.Half : ((velocity_ - vector6) * vector8 / RVOMath.absSq(vector8)));
			MyFloat myFloat12 = (velocity_ - vector6) * vector4;
			MyFloat myFloat13 = (velocity_ - vector7) * vector5;
			if ((myFloat11 < MyFloat.Zero && myFloat12 < MyFloat.Zero) || (obstacle == obstacle2 && myFloat12 < MyFloat.Zero && myFloat13 < MyFloat.Zero))
			{
				Vector2 vector9 = RVOMath.normalize(velocity_ - vector6);
				item.direction = new Vector2(vector9.y(), -vector9.x());
				item.point = vector6 + radius_ * myFloat * vector9;
				orcaLines_.Add(item);
				continue;
			}
			if (myFloat11 > MyFloat.One && myFloat13 < MyFloat.Zero)
			{
				Vector2 vector10 = RVOMath.normalize(velocity_ - vector7);
				item.direction = new Vector2(vector10.y(), -vector10.x());
				item.point = vector7 + radius_ * myFloat * vector10;
				orcaLines_.Add(item);
				continue;
			}
			MyFloat myFloat14 = ((myFloat11 < MyFloat.Zero || myFloat11 > MyFloat.One || obstacle == obstacle2) ? MyFloat.PositiveInfinity : RVOMath.absSq(velocity_ - (vector6 + myFloat11 * vector8)));
			MyFloat myFloat15 = ((myFloat12 < MyFloat.Zero) ? MyFloat.PositiveInfinity : RVOMath.absSq(velocity_ - (vector6 + myFloat12 * vector4)));
			MyFloat myFloat16 = ((myFloat13 < MyFloat.Zero) ? MyFloat.PositiveInfinity : RVOMath.absSq(velocity_ - (vector7 + myFloat13 * vector5)));
			if (myFloat14 <= myFloat15 && myFloat14 <= myFloat16)
			{
				item.direction = -obstacle.direction_;
				item.point = vector6 + radius_ * myFloat * new Vector2(-item.direction.y(), item.direction.x());
				orcaLines_.Add(item);
			}
			else if (myFloat15 <= myFloat16)
			{
				if (!flag2)
				{
					item.direction = vector4;
					item.point = vector6 + radius_ * myFloat * new Vector2(-item.direction.y(), item.direction.x());
					orcaLines_.Add(item);
				}
			}
			else if (!flag3)
			{
				item.direction = -vector5;
				item.point = vector7 + radius_ * myFloat * new Vector2(-item.direction.y(), item.direction.x());
				orcaLines_.Add(item);
			}
		}
		int count = orcaLines_.Count;
		MyFloat myFloat17 = MyFloat.One / timeHorizon_;
		Line item2 = default;
		for (int k = 0; k < agentNeighbors_.Count; k++)
		{
			Agent value = agentNeighbors_.get_Item(k).Value;
			Vector2 vector11 = value.position_ - position_;
			Vector2 vector12 = velocity_ - value.velocity_;
			MyFloat myFloat18 = RVOMath.absSq(vector11);
			MyFloat myFloat19 = radius_ + value.radius_;
			MyFloat myFloat20 = RVOMath.sqr(myFloat19);
			Vector2 vector15;
			if (myFloat18 > myFloat20)
			{
				Vector2 vector13 = vector12 - myFloat17 * vector11;
				MyFloat myFloat21 = RVOMath.absSq(vector13);
				MyFloat myFloat22 = vector13 * vector11;
				if (myFloat22 < MyFloat.Zero && RVOMath.sqr(myFloat22) > myFloat20 * myFloat21)
				{
					MyFloat myFloat23 = RVOMath.sqrt(myFloat21);
					Vector2 vector14 = vector13 / myFloat23;
					item2.direction = new Vector2(vector14.y(), -vector14.x());
					vector15 = (myFloat19 * myFloat17 - myFloat23) * vector14;
				}
				else
				{
					MyFloat myFloat24 = RVOMath.sqrt(myFloat18 - myFloat20);
					if (RVOMath.det(vector11, vector13) > MyFloat.Zero)
					{
						item2.direction = new Vector2(vector11.x() * myFloat24 - vector11.y() * myFloat19, vector11.x() * myFloat19 + vector11.y() * myFloat24) / myFloat18;
					}
					else
					{
						item2.direction = -new Vector2(vector11.x() * myFloat24 + vector11.y() * myFloat19, -vector11.x() * myFloat19 + vector11.y() * myFloat24) / myFloat18;
					}
					vector15 = vector12 * item2.direction * item2.direction - vector12;
				}
			}
			else
			{
				MyFloat myFloat25 = MyFloat.One / ((detalTime == 0f) ? Simulator.Instance.timeStep_ : ((MyFloat)detalTime));
				Vector2 vector16 = vector12 - myFloat25 * vector11;
				MyFloat myFloat26 = RVOMath.abs(vector16);
				Vector2 vector17 = vector16 / myFloat26;
				item2.direction = new Vector2(vector17.y(), -vector17.x());
				vector15 = (myFloat19 * myFloat25 - myFloat26) * vector17;
			}
			item2.point = velocity_ + MyFloat.Half * vector15;
			orcaLines_.Add(item2);
		}
		int num = linearProgram2(orcaLines_, maxSpeed_, prefVelocity_, msDirectionOpt, ref newVelocity_);
		if (num < orcaLines_.Count)
		{
			linearProgram3(orcaLines_, count, num, maxSpeed_, ref newVelocity_);
		}
	}

	internal void insertAgentNeighbor(Agent agent, ref MyFloat rangeSq)
	{
		if (this == agent)
		{
			return;
		}
		MyFloat myFloat = RVOMath.absSq(position_ - agent.position_);
		if (myFloat < rangeSq)
		{
			if (agentNeighbors_.Count < maxNeighbors_)
			{
				agentNeighbors_.Add(new KeyValuePair<MyFloat, Agent>(myFloat, agent));
			}
			int num = agentNeighbors_.Count - 1;
			while (num != 0 && myFloat < agentNeighbors_.get_Item(num - 1).Key)
			{
				agentNeighbors_.set_Item(num, agentNeighbors_.get_Item(num - 1));
				num--;
			}
			agentNeighbors_.set_Item(num, new KeyValuePair<MyFloat, Agent>(myFloat, agent));
			if (agentNeighbors_.Count == maxNeighbors_)
			{
				rangeSq = agentNeighbors_.get_Item(agentNeighbors_.Count - 1).Key;
			}
		}
	}

	internal void insertObstacleNeighbor(Obstacle obstacle, MyFloat rangeSq)
	{
		Obstacle next_ = obstacle.next_;
		MyFloat myFloat = RVOMath.distSqPointLineSegment(obstacle.point_, next_.point_, position_);
		if (myFloat < rangeSq)
		{
			obstacleNeighbors_.Add(new KeyValuePair<MyFloat, Obstacle>(myFloat, obstacle));
			int num = obstacleNeighbors_.Count - 1;
			while (num != 0 && myFloat < obstacleNeighbors_.get_Item(num - 1).Key)
			{
				obstacleNeighbors_.set_Item(num, obstacleNeighbors_.get_Item(num - 1));
				num--;
			}
			obstacleNeighbors_.set_Item(num, new KeyValuePair<MyFloat, Obstacle>(myFloat, obstacle));
		}
	}

	internal void update()
	{
		velocity_ = newVelocity_;
		position_ += velocity_ * ((detalTime == 0f) ? Simulator.Instance.timeStep_ : ((MyFloat)detalTime));
	}

	internal void SetNewVelocity(Vector2 velocity)
	{
		newVelocity_ = velocity;
	}

	private bool linearProgram1(IList<Line> lines, int lineNo, MyFloat radius, Vector2 optVelocity, bool directionOpt, ref Vector2 result)
	{
		MyFloat myFloat = lines.get_Item(lineNo).point * lines.get_Item(lineNo).direction;
		MyFloat myFloat2 = RVOMath.sqr(myFloat) + RVOMath.sqr(radius) - RVOMath.absSq(lines.get_Item(lineNo).point);
		if (myFloat2 < MyFloat.Zero)
		{
			return false;
		}
		MyFloat myFloat3 = RVOMath.sqrt(myFloat2);
		MyFloat myFloat4 = -myFloat - myFloat3;
		MyFloat myFloat5 = -myFloat + myFloat3;
		for (int i = 0; i < lineNo; i++)
		{
			MyFloat myFloat6 = RVOMath.det(lines.get_Item(lineNo).direction, lines.get_Item(i).direction);
			MyFloat myFloat7 = RVOMath.det(lines.get_Item(i).direction, lines.get_Item(lineNo).point - lines.get_Item(i).point);
			if (RVOMath.fabs(myFloat6) <= MyFloat.RVO_EPSILON)
			{
				if (myFloat7 < MyFloat.Zero)
				{
					return false;
				}
				continue;
			}
			MyFloat val = myFloat7 / myFloat6;
			if (myFloat6 >= MyFloat.Zero)
			{
				myFloat5 = MyMath.Min(myFloat5, val);
			}
			else
			{
				myFloat4 = MyMath.Max(myFloat4, val);
			}
			if (myFloat4 > myFloat5)
			{
				return false;
			}
		}
		if (directionOpt)
		{
			if (optVelocity * lines.get_Item(lineNo).direction > MyFloat.Zero)
			{
				result = lines.get_Item(lineNo).point + myFloat5 * lines.get_Item(lineNo).direction;
			}
			else
			{
				result = lines.get_Item(lineNo).point + myFloat4 * lines.get_Item(lineNo).direction;
			}
		}
		else
		{
			MyFloat myFloat8 = lines.get_Item(lineNo).direction * (optVelocity - lines.get_Item(lineNo).point);
			if (myFloat8 < myFloat4)
			{
				result = lines.get_Item(lineNo).point + myFloat4 * lines.get_Item(lineNo).direction;
			}
			else if (myFloat8 > myFloat5)
			{
				result = lines.get_Item(lineNo).point + myFloat5 * lines.get_Item(lineNo).direction;
			}
			else
			{
				result = lines.get_Item(lineNo).point + myFloat8 * lines.get_Item(lineNo).direction;
			}
		}
		return true;
	}

	private int linearProgram2(IList<Line> lines, MyFloat radius, Vector2 optVelocity, bool directionOpt, ref Vector2 result)
	{
		if (directionOpt)
		{
			result = optVelocity * radius;
		}
		else if (RVOMath.absSq(optVelocity) > RVOMath.sqr(radius))
		{
			result = RVOMath.normalize(optVelocity) * radius;
		}
		else
		{
			result = optVelocity;
		}
		for (int i = 0; i < lines.Count; i++)
		{
			if (RVOMath.det(lines.get_Item(i).direction, lines.get_Item(i).point - result) > MyFloat.Zero)
			{
				Vector2 vector = result;
				if (!linearProgram1(lines, i, radius, optVelocity, directionOpt, ref result))
				{
					result = vector;
					return i;
				}
			}
		}
		return lines.Count;
	}

	private Vector2 InterPoint(Line a, Line b)
	{
		Vector2 vector = a.point - b.point;
		MyFloat myFloat = RVOMath.det(b.direction, vector) / RVOMath.det(a.direction, b.direction);
		return a.point + a.direction * myFloat;
	}

	private void linearProgram3(IList<Line> lines, int numObstLines, int beginLine, MyFloat radius, ref Vector2 result)
	{
		MyFloat myFloat = MyFloat.Zero;
		Line item = default;
		for (int i = beginLine; i < lines.Count; i++)
		{
			if (!(RVOMath.det(lines.get_Item(i).direction, lines.get_Item(i).point - result) > myFloat))
			{
				continue;
			}
			cacheLinearList.Clear();
			for (int j = 0; j < numObstLines; j++)
			{
				cacheLinearList.Add(lines.get_Item(j));
			}
			for (int k = numObstLines; k < i; k++)
			{
				MyFloat myFloat2 = RVOMath.det(lines.get_Item(i).direction, lines.get_Item(k).direction);
				if (RVOMath.fabs(myFloat2) <= MyFloat.RVO_EPSILON)
				{
					if (lines.get_Item(i).direction * lines.get_Item(k).direction > MyFloat.Zero)
					{
						continue;
					}
					item.point = MyFloat.Half * (lines.get_Item(i).point + lines.get_Item(k).point);
				}
				else
				{
					item.point = lines.get_Item(i).point + RVOMath.det(lines.get_Item(k).direction, lines.get_Item(i).point - lines.get_Item(k).point) / myFloat2 * lines.get_Item(i).direction;
				}
				item.direction = RVOMath.normalize(lines.get_Item(k).direction - lines.get_Item(i).direction);
				cacheLinearList.Add(item);
			}
			Vector2 vector = result;
			if (linearProgram2(cacheLinearList, radius, new Vector2(-lines.get_Item(i).direction.y(), lines.get_Item(i).direction.x()), directionOpt: true, ref result) < cacheLinearList.Count)
			{
				result = vector;
			}
			myFloat = RVOMath.det(lines.get_Item(i).direction, lines.get_Item(i).point - result);
		}
	}
}
