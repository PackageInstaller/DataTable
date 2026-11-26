using System.Collections.Generic;
using System.Threading;
using Lens.Gameplay.Modules.BigWorld;

namespace RVOFix;

public class Simulator
{
	internal IList<Agent> agents_;

	internal IList<Obstacle> obstacles_;

	internal IList<ObstacleGroup> obstacleGroups_;

	internal KdTree kdTree_;

	internal MyFloat timeStep_;

	private static Simulator instance_ = new Simulator();

	private Agent defaultAgent_;

	private ManualResetEvent[] doneEvents_;

	private int numWorkers_;

	private MyFloat globalTime_;

	private int m_randomObstacleId;

	private int m_randomObstacleGroupId;

	public static Simulator Instance
	{
		get
		{
			if (instance_ == null)
			{
				instance_ = new Simulator();
			}
			return instance_;
		}
	}

	public int GetObstacleGroupsCount()
	{
		return obstacleGroups_.Count;
	}

	public Dictionary<int, List<MyVector3>> BuildObstacleMap()
	{
		Dictionary<int, List<MyVector3>> dictionary = new Dictionary<int, List<MyVector3>>();
		for (int i = 0; i < obstacleGroups_.Count; i++)
		{
			int id_ = obstacleGroups_.get_Item(i).id_;
			dictionary.Add(id_, new List<MyVector3>());
			for (int j = 0; j < obstacleGroups_.get_Item(i).obstacles_.Count; j++)
			{
				dictionary.get_Item(id_).Add(new MyVector3(obstacleGroups_.get_Item(i).obstacles_.get_Item(j).point_.x(), 0, obstacleGroups_.get_Item(i).obstacles_.get_Item(j).point_.y()));
			}
		}
		return dictionary;
	}

	public int GetObstacleId()
	{
		return ++m_randomObstacleId;
	}

	public int GetObstacleGroupId()
	{
		return ++m_randomObstacleGroupId;
	}

	public int addAgent(Vector2 position)
	{
		if (defaultAgent_ == null)
		{
			return -1;
		}
		Agent agent = new Agent();
		agent.id_ = agents_.Count;
		agent.maxNeighbors_ = defaultAgent_.maxNeighbors_;
		agent.maxSpeed_ = defaultAgent_.maxSpeed_;
		agent.neighborDist_ = defaultAgent_.neighborDist_;
		agent.position_ = position;
		agent.radius_ = defaultAgent_.radius_;
		agent.timeHorizon_ = defaultAgent_.timeHorizon_;
		agent.timeHorizonObst_ = defaultAgent_.timeHorizonObst_;
		agent.velocity_ = defaultAgent_.velocity_;
		agent.enable_ = true;
		agents_.Add(agent);
		return agent.id_;
	}

	public void RemoveAgent(int agentId)
	{
		for (int i = 0; i < agents_.Count; i++)
		{
			if (agents_.get_Item(i).id_ == agentId)
			{
				agents_.get_Item(i).radius_ = 0;
				break;
			}
		}
	}

	public int addAgent(Vector2 position, MyFloat neighborDist, int maxNeighbors, MyFloat timeHorizon, MyFloat timeHorizonObst, MyFloat radius, MyFloat maxSpeed, Vector2 velocity)
	{
		Agent agent = new Agent();
		agent.id_ = agents_.Count;
		agent.maxNeighbors_ = maxNeighbors;
		agent.maxSpeed_ = maxSpeed;
		agent.neighborDist_ = neighborDist;
		agent.position_ = position;
		agent.radius_ = radius;
		agent.timeHorizon_ = timeHorizon;
		agent.timeHorizonObst_ = timeHorizonObst;
		agent.velocity_ = velocity;
		agents_.Add(agent);
		return agent.id_;
	}

	public int addObstacle(IList<Vector2> vertices)
	{
		if (vertices.Count < 2)
		{
			return -1;
		}
		int count = obstacles_.Count;
		ObstacleGroup obstacleGroup = new ObstacleGroup();
		obstacleGroup.id_ = GetObstacleGroupId();
		for (int i = 0; i < vertices.Count; i++)
		{
			Obstacle obstacle = new Obstacle();
			obstacle.point_ = vertices.get_Item(i);
			if (i != 0)
			{
				obstacle.previous_ = obstacles_.get_Item(obstacles_.Count - 1);
				obstacle.previous_.next_ = obstacle;
			}
			if (i == vertices.Count - 1)
			{
				obstacle.next_ = obstacles_.get_Item(count);
				obstacle.next_.previous_ = obstacle;
			}
			obstacle.direction_ = RVOMath.normalize(vertices.get_Item((i != vertices.Count - 1) ? (i + 1) : 0) - vertices.get_Item(i));
			if (vertices.Count == 2)
			{
				obstacle.convex_ = true;
			}
			else
			{
				obstacle.convex_ = RVOMath.leftOf(vertices.get_Item((i == 0) ? (vertices.Count - 1) : (i - 1)), vertices.get_Item(i), vertices.get_Item((i != vertices.Count - 1) ? (i + 1) : 0)) >= MyFloat.Zero;
			}
			obstacle.id_ = GetObstacleId();
			obstacles_.Add(obstacle);
			obstacleGroup.obstacles_.Add(obstacle);
		}
		obstacleGroups_.Add(obstacleGroup);
		return obstacleGroup.id_;
	}

	public void RemoveObstacle(int groupId)
	{
		for (int i = 0; i < obstacleGroups_.Count; i++)
		{
			if (obstacleGroups_.get_Item(i).id_ != groupId)
			{
				continue;
			}
			for (int j = 0; j < obstacleGroups_.get_Item(i).obstacles_.Count; j++)
			{
				for (int k = 0; k < obstacles_.Count; k++)
				{
					if (obstacles_.get_Item(k).id_ == obstacleGroups_.get_Item(i).obstacles_.get_Item(j).id_)
					{
						obstacles_.RemoveAt(k);
						break;
					}
				}
			}
			obstacleGroups_.RemoveAt(i);
			break;
		}
	}

	public void Clear()
	{
		agents_ = new List<Agent>();
		defaultAgent_ = null;
		kdTree_ = new KdTree();
		obstacleGroups_ = new List<ObstacleGroup>();
		obstacles_ = new List<Obstacle>();
		globalTime_ = MyFloat.Zero;
		timeStep_ = MyFloat.One / 10;
		m_randomObstacleId = 0;
		m_randomObstacleGroupId = 0;
	}

	public MyFloat doStep()
	{
		kdTree_.buildAgentTree();
		for (int i = 0; i < agents_.Count; i++)
		{
			if (agents_.get_Item(i).enable_)
			{
				agents_.get_Item(i).computeNeighbors();
				agents_.get_Item(i).computeNewVelocity();
			}
			else
			{
				agents_.get_Item(i).SetNewVelocity(agents_.get_Item(i).prefVelocity_);
			}
		}
		for (int j = 0; j < agents_.Count; j++)
		{
			agents_.get_Item(j).update();
		}
		globalTime_ += timeStep_;
		return globalTime_;
	}

	public int getAgentAgentNeighbor(int agentNo, int neighborNo)
	{
		return agents_.get_Item(agentNo).agentNeighbors_.get_Item(neighborNo).Value.id_;
	}

	public int getAgentMaxNeighbors(int agentNo)
	{
		return agents_.get_Item(agentNo).maxNeighbors_;
	}

	public MyFloat getAgentMaxSpeed(int agentNo)
	{
		return agents_.get_Item(agentNo).maxSpeed_;
	}

	public MyFloat getAgentNeighborDist(int agentNo)
	{
		return agents_.get_Item(agentNo).neighborDist_;
	}

	public int getAgentNumAgentNeighbors(int agentNo)
	{
		return agents_.get_Item(agentNo).agentNeighbors_.Count;
	}

	public int getAgentNumObstacleNeighbors(int agentNo)
	{
		return agents_.get_Item(agentNo).obstacleNeighbors_.Count;
	}

	public int getAgentObstacleNeighbor(int agentNo, int neighborNo)
	{
		return agents_.get_Item(agentNo).obstacleNeighbors_.get_Item(neighborNo).Value.id_;
	}

	public IList<Line> getAgentOrcaLines(int agentNo)
	{
		return agents_.get_Item(agentNo).orcaLines_;
	}

	public Vector2 getAgentPosition(int agentNo)
	{
		return agents_.get_Item(agentNo).position_;
	}

	public Vector2 getAgentPrefVelocity(int agentNo)
	{
		return agents_.get_Item(agentNo).prefVelocity_;
	}

	public MyFloat getAgentRadius(int agentNo)
	{
		return agents_.get_Item(agentNo).radius_;
	}

	public MyFloat getAgentTimeHorizon(int agentNo)
	{
		return agents_.get_Item(agentNo).timeHorizon_;
	}

	public MyFloat getAgentTimeHorizonObst(int agentNo)
	{
		return agents_.get_Item(agentNo).timeHorizonObst_;
	}

	public Vector2 getAgentVelocity(int agentNo)
	{
		return agents_.get_Item(agentNo).velocity_;
	}

	public MyFloat getGlobalTime()
	{
		return globalTime_;
	}

	public int getNumAgents()
	{
		return agents_.Count;
	}

	public int getNumObstacleVertices()
	{
		return obstacles_.Count;
	}

	public int GetNumWorkers()
	{
		return numWorkers_;
	}

	public Vector2 getObstacleVertex(int vertexNo)
	{
		return obstacles_.get_Item(vertexNo).point_;
	}

	public int getNextObstacleVertexNo(int vertexNo)
	{
		return obstacles_.get_Item(vertexNo).next_.id_;
	}

	public int getPrevObstacleVertexNo(int vertexNo)
	{
		return obstacles_.get_Item(vertexNo).previous_.id_;
	}

	public MyFloat getTimeStep()
	{
		return timeStep_;
	}

	public void processObstacles()
	{
		kdTree_.buildObstacleTree();
	}

	public bool queryVisibility(Vector2 point1, Vector2 point2, MyFloat radius)
	{
		return kdTree_.queryVisibility(point1, point2, radius);
	}

	public void setAgentDefaults(MyFloat neighborDist, int maxNeighbors, MyFloat timeHorizon, MyFloat timeHorizonObst, MyFloat radius, MyFloat maxSpeed, Vector2 velocity)
	{
		if (defaultAgent_ == null)
		{
			defaultAgent_ = new Agent();
		}
		defaultAgent_.maxNeighbors_ = maxNeighbors;
		defaultAgent_.maxSpeed_ = maxSpeed;
		defaultAgent_.neighborDist_ = neighborDist;
		defaultAgent_.radius_ = radius;
		defaultAgent_.timeHorizon_ = timeHorizon;
		defaultAgent_.timeHorizonObst_ = timeHorizonObst;
		defaultAgent_.velocity_ = velocity;
	}

	public void setAgentMaxNeighbors(int agentNo, int maxNeighbors)
	{
		agents_.get_Item(agentNo).maxNeighbors_ = maxNeighbors;
	}

	public void setAgentMaxSpeed(int agentNo, MyFloat maxSpeed)
	{
		agents_.get_Item(agentNo).maxSpeed_ = maxSpeed;
	}

	public void setAgentNeighborDist(int agentNo, MyFloat neighborDist)
	{
		agents_.get_Item(agentNo).neighborDist_ = neighborDist;
	}

	public void setAgentPosition(int agentNo, Vector2 position)
	{
		if (agentNo < agents_.Count)
		{
			agents_.get_Item(agentNo).position_ = position;
		}
	}

	public void setAgentPrefVelocity(int agentNo, Vector2 prefVelocity)
	{
		if (agentNo < agents_.Count)
		{
			agents_.get_Item(agentNo).prefVelocity_ = prefVelocity;
			if (prefVelocity.x() == 0 && prefVelocity.y() == 0)
			{
				agents_.get_Item(agentNo).mass_ = 10;
			}
			else
			{
				agents_.get_Item(agentNo).mass_ = 1;
			}
		}
	}

	public void setAgentRadius(int agentNo, MyFloat radius)
	{
		agents_.get_Item(agentNo).radius_ = radius;
	}

	public void setAgentMass(int agentNo, MyFloat mass_)
	{
		agents_.get_Item(agentNo).mass_ = mass_;
	}

	public void setAgentTimeStep(int agentNo, float detalTime_)
	{
		agents_.get_Item(agentNo).detalTime = detalTime_;
	}

	public void setAgentTimeHorizon(int agentNo, MyFloat timeHorizon)
	{
		agents_.get_Item(agentNo).timeHorizon_ = timeHorizon;
	}

	public void setAgentTimeHorizonObst(int agentNo, MyFloat timeHorizonObst)
	{
		agents_.get_Item(agentNo).timeHorizonObst_ = timeHorizonObst;
	}

	public void setAgentVelocity(int agentNo, Vector2 velocity)
	{
		agents_.get_Item(agentNo).velocity_ = velocity;
	}

	public void SetAgentEnable(int agentNo, bool enable)
	{
		agents_.get_Item(agentNo).enable_ = enable;
	}

	public void setGlobalTime(MyFloat globalTime)
	{
		globalTime_ = globalTime;
	}

	public void setTimeStep(MyFloat timeStep)
	{
		timeStep_ = timeStep;
	}

	private Simulator()
	{
		Clear();
	}

	public void Reset()
	{
		agents_.Clear();
		defaultAgent_ = null;
		kdTree_ = new KdTree();
		obstacleGroups_.Clear();
		obstacles_.Clear();
		globalTime_ = MyFloat.Zero;
		timeStep_ = MyFloat.One / 10;
		m_randomObstacleId = 0;
		m_randomObstacleGroupId = 0;
	}

	public void ClearAllAgents()
	{
		agents_.Clear();
	}

	public void ClearAllObstacles()
	{
		obstacleGroups_.Clear();
		obstacles_.Clear();
		m_randomObstacleId = 0;
		m_randomObstacleGroupId = 0;
	}

	public void Dispose()
	{
		instance_ = null;
	}

	public List<int> GetAllAgentID()
	{
		return new List<int>();
	}
}
