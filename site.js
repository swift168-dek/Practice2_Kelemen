const form = document.querySelector("#course-form");
const method = document.querySelector("#method");

if (form && method) {
  method.addEventListener("change", () => {
    const useGet = method.value === "get";
    form.method = useGet ? "get" : "post";
    form.action = useGet
      ? "https://httpbin.org/get"
      : "https://httpbin.org/post";
  });
}
