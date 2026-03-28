using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("移动设置 (Movement)")]
    public float walkSpeed = 5f;        // 行走速度
    public float sprintSpeed = 10f;     // 奔跑速度 (Shift)
    public float jumpHeight = 1.5f;     // 跳跃高度
    public float gravity = -15f;        // 重力
    public float animSpeed = 0f;     //动画速度
    [Header("视角设置 (Camera Look)")]
    public Transform cameraTarget;      // 赋值为刚刚创建的 CameraTarget 子物体
    public float mouseSensitivity = 2f; // 鼠标灵敏度
    public float topClamp = -40f;       // 向上看的最大角度限制
    public float bottomClamp = 70f;     // 向下看的最大角度限制

    [Header("状态 (Status)")]
    public bool canControl = true;

    private CharacterController controller;
    private Vector3 velocity;
    private float cameraPitch = 0f;     // 记录当前摄像机目标的俯仰角
    private Animator animator;
    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        // 锁定鼠标光标到屏幕中心并隐藏，方便测试
       // Cursor.lockState = CursorLockMode.Locked;
       // Cursor.visible = false;
    }

    void Update()
    {
        HandleCameraLook();
        HandleMovement();
    }

    private void HandleCameraLook()
    {
        if (!canControl) return;
        // 获取鼠标输入
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // 1. 左右旋转整个玩家对象 (Yaw)
        transform.Rotate(Vector3.up * mouseX);

        // 2. 上下旋转摄像机目标 (Pitch)
        cameraPitch -= mouseY;
        cameraPitch = Mathf.Clamp(cameraPitch, topClamp, bottomClamp); // 限制抬头/低头的角度

        // 应用旋转到 CameraTarget
        cameraTarget.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
    }

    private void HandleMovement()
    {
        // 检查是否在地面
        bool isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            // 给一个微小的持续向下的力，确保 CharacterController 牢牢贴住地面
            velocity.y = -2f;
        }

        // 获取键盘 WASD 移动输入
        float x = 0f;
        float z = 0f;
        if (canControl)
        {
            x = Input.GetAxis("Horizontal");
            z = Input.GetAxis("Vertical");
        }

        //控制动画速度
        Vector3 inputdir = new Vector3(x, 0, z);
        float inputMagnitude = inputdir.magnitude;
        if (inputMagnitude>0.1)
        {
           animSpeed = Input.GetKey(KeyCode.LeftShift) ? 2f : 1f;
          
        }
        else
        {
            animSpeed = 0f;
        }
        animator.SetFloat("Speed", animSpeed);


        // 检查是否按住左 Shift 键加速
        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : walkSpeed;

        if(currentSpeed==sprintSpeed) Debug.Log("anxia");

        // 根据玩家当前的朝向计算移动方向
        Vector3 move = transform.right * x + transform.forward * z;

        // 执行水平移动
        controller.Move(move * currentSpeed * Time.deltaTime);

      
        // 处理跳跃 (Space)
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            // 物理公式：v = sqrt(h * -2 * g)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // 应用重力
        velocity.y += gravity * Time.deltaTime;

        // 执行垂直移动 (重力与跳跃)
        controller.Move(velocity * Time.deltaTime);
    }

}