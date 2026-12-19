using System;
using Games.Rebuilt.Components;
using Games.Rebuilt.Robots;
using MoSimCore.BaseClasses.GameManagement;
using MoSimCore.Enums;
using MoSimLib;
using RobotFramework.Components;
using RobotFramework.Controllers.PidSystems;
using RobotFramework.Enums;
using UnityEngine;
using UnityEngine.Serialization;

public class HarvardWestlakeRobotics : RebuiltRobotBase
{
    // Joints and rollers: add serialized GenericJoint / RollerGroup references here.
    [Header("Joints")]
    [SerializeField] private GenericJoint hangSlide;
    [SerializeField] private GenericJoint leftWrist;
    [SerializeField] private RollerGroup leftRollers;
    // [SerializeField] private GenericJoint rightWrist;
    // [SerializeField] private RollerGroup rightRollers;

    // PIDs: add serialized PidConstants here.
    [Header("Pids")]
    [SerializeField] private PidConstants hangSlidePid;
    [SerializeField] private PidConstants wristPid;

    // Interpolations: add serialized RebuiltInterpolation references here.

    // Mechanism values: add serialized angles, distances, and speeds here.

    // Runtime state: add target positions, toggles, and the auto-aim controller here.
    private float hangTarget;
    private float leftWristTarget;
    // private float rightWristTarget;

    protected override void Init()
    {
        // TODO: Set initial PIDs, targets, and toggles; initialize interpolation maps.
        hangSlide.SetPid(hangSlidePid);
        leftWrist.SetPid(wristPid);
        // rightWrist.SetPid(wristPid);

        hangTarget = 0f;
        leftWristTarget = 0f;
        // rightWristTarget = -65f;

        Scheduler.AddSubsystems(Hang, LeftWrist);
        Scheduler.AddProtectedSystem(UpdateJoints);
        Scheduler.AddLateRecursive(UpdatePids);
    }

    private void UpdatePids()
    {
        // TODO: Update each joint's PID constants for live tuning.
        hangSlide.UpdatePid(hangSlidePid);
        leftWrist.UpdatePid(wristPid);
    }

    private void Hang()
    {
        // TODO: Read ClimbAction and choose the climber target.
        if (ClimbAction)
        {
            hangTarget = 12.5f;
        }
        else
        {
            hangTarget = 0f;
        }
    }

    private void LeftWrist()
    {
        // TODO: Read IntakeAction and choose the wrist target.
        if (IntakeAction)
        {
            leftWristTarget = 65f;
            leftRollers.SetRpm(-992.9f);
        }
        else
        {
            leftWristTarget = 0f;
            leftRollers.SetRpm(0f);
        }
    }

    // private void RightWrist()
    // {
    //     // TODO: Read IntakeAction and choose the wrist target.
    //     if (OuttakeAction)
    //     {
    //         rightWristTarget = 0f;
    //         rightRollers.SetRpm(-992.9f);
    //     }
    //     else
    //     {
    //         rightWristTarget = -65f;
    //         rightRollers.SetRpm(0f);
    //     }
    // }

    private void Intake()
    {
        // TODO: Read IntakeAction / StowAction and control deployment and rollers.
        // Call WobbleIntake() here if the mechanism supports it.
    }

    private void Hopper()
    {
        // TODO: Choose the hopper target and indexer behavior.
    }

    private void HandleAutoAim()
    {
        // TODO: Select hub / pass targeting and request auto-aim.
    }

    private void Shooter()
    {
        // TODO: Gate feeding on shooting inputs and alignment; set flywheel / hood targets.
        // Call SetInterpMap() when selecting the shot's interpolation maps.
    }

    private void SetInterpMap()
    {
        // TODO: Select the hub / pass maps for the flywheel and hood.
    }

    private void UpdateJoints()
    {
        // TODO: Apply the target positions chosen by the subsystems to the joints.
        hangSlide.SetLinearTarget(hangTarget).withAxis(JointAxis.Y);
        leftWrist.SetTargetAngle(leftWristTarget).withAxis(JointAxis.Z);
        // rightWrist.SetTargetAngle(rightWristTarget).withAxis(JointAxis.Z);
    }

    private void WobbleIntake()
    {
        // TODO: Adjust the intake target to clear a jam or agitate fuel.
    }
}
